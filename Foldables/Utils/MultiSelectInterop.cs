using System;
using BepInEx.Unity.IL2CPP;
using EFT.InventoryLogic;
using EFT.UI;
using HarmonyLib;
using Range = SemanticVersioning.Range;

namespace Foldables.Utils;

internal static class MultiSelectInterop
{
    private static readonly Range _requiredVersion = new("~7.0.0");

    private static bool? _uiFixesLoaded;
    private static Func<int> _getCountMethod;
    private static Action<ItemUiContext, EItemInfoButton, Func<object, Il2CppSystem.Threading.Tasks.Task>, bool> _applyAllMethod;
    private static AccessTools.FieldRef<object, ItemContext> _contextField;

    /// <summary>
    /// <c>Count</c> represents the number of items in the current selection, 0 if UI Fixes is not present.
    /// </summary>
    public static int Count => Loaded() ? _getCountMethod() : 0;

    /// <summary>
    /// Return MultiSelectItem.Context, null if UI Fixes is not present.
    /// </summary>
    public static ItemContext GetItemContext(object multiSelectItem) => Loaded() ? _contextField(multiSelectItem) : null;

    /// <summary>
    /// This method takes a <c>Func</c> and calls it *sequentially* on each item in the current selection.
    /// Will no-op if UI Fixes is not present.
    /// </summary>
    /// <param name="func">The function to call on each item.</param>
    /// <param name="interaction">The type of interaction to be done.</param>
    /// <param name="allOrNothing">If the function must be possible for all selected items.</param>
    /// <param name="itemUiContext">Optional <c>ItemUiContext</c>; will use <c>ItemUiContext.Instance</c> if not provided.</param>
    public static void ApplyAll(
        Func<object, Il2CppSystem.Threading.Tasks.Task> func,
        EItemInfoButton interaction,
        bool allOrNothing,
        ItemUiContext itemUiContext = null
    )
    {
        if (!Loaded())
        {
            return;
        }

        itemUiContext = itemUiContext != null ? itemUiContext : ItemUiContext.Instance;
        _applyAllMethod(itemUiContext, interaction, func, allOrNothing);
    }

    private static bool Loaded()
    {
        if (_uiFixesLoaded.HasValue)
        {
            return _uiFixesLoaded.Value;
        }
        var present = IL2CPPChainloader.Instance.Plugins.TryGetValue("com.tyfon.uifixes", out var pluginInfo);
        var correctVersion = present && _requiredVersion.IsSatisfied(pluginInfo.Metadata.Version, true);
        _uiFixesLoaded = present && correctVersion;

        if (_uiFixesLoaded.Value)
        {
            try
            {
                var multiSelectType = Type.GetType("UIFixes.MultiSelect, Tyfon.UIFixes");
                var applyAllMethodInfo = AccessTools.Method(multiSelectType, "ApplyAll");
                _applyAllMethod = AccessTools.MethodDelegate<
                    Action<ItemUiContext, EItemInfoButton, Func<object, Il2CppSystem.Threading.Tasks.Task>, bool>
                >(applyAllMethodInfo);

                var multiSelectItemType = Type.GetType("UIFixes.MultiSelectItem, Tyfon.UIFixes");
                _contextField = AccessTools.FieldRefAccess<ItemContext>(multiSelectItemType, "_context");

                var multiSelectControllerType = Type.GetType("UIFixes.MultiSelectController, Tyfon.UIFixes");
                var getCountMethodInfo = AccessTools.Method(multiSelectControllerType, "GetCount");
                _getCountMethod = AccessTools.MethodDelegate<Func<int>>(getCountMethodInfo);

                if (_applyAllMethod is null || _getCountMethod is null)
                {
                    throw new InvalidOperationException("UI Fixes interop: Required method or field could not be found.");
                }

                L.Info("UI Fixes interop loaded successfully");
            }
            catch (Exception ex)
            {
                L.Error($"UI Fixes {pluginInfo!.Metadata.Version} is present but something went wrong. Interop will not work\n{ex}");
                _uiFixesLoaded = false;
            }
        }

        if (present && !correctVersion)
        {
            L.Warning(
                $"UI Fixes {pluginInfo.Metadata.Version} is present but minimum version: {_requiredVersion} is required, interop will not work"
            );
        }

        return _uiFixesLoaded.Value;
    }
}
