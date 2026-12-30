using System;
using System.Reflection;
using Comfort.Common;
using EFT.InventoryLogic;
using EFT.UI;
using Foldables.Models.Items;
using Foldables.Utils;
using SPTushonka.Reflection.Patching;

namespace Foldables.Patches.Operations;

/// <summary>
/// Replace call to ItemUiContext.FoldItem with ours with delay. Also handle MultiSelect
/// </summary>
/// <remarks>
/// Can't patch ItemUiContext.FoldItem directly since ItemUiContext loses ItemContext on pointer exit,
/// so middle mouse click works to close open windows, but selecting fold/unfold dropdown will not.
/// </remarks>
public class CallToFoldItemPatch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return typeof(BaseItemContextInteractions).GetMethod(nameof(BaseItemContextInteractions.ExecuteInteractionInternal));
    }

    [PatchPrefix]
    public static bool Prefix(BaseItemContextInteractions __instance, EItemInfoButton interaction)
    {
        if (interaction != EItemInfoButton.Fold && interaction != EItemInfoButton.Unfold)
        {
            return true;
        }
        if (__instance.Item is not IFoldable foldableItem)
        {
            return true;
        }

        if (MultiSelectInterop.Count > 1)
        {
            MultiSelectInterop.ApplyAll(
                (obj) =>
                {
                    var itemContext = MultiSelectInterop.GetItemContext(obj);
                    if (itemContext == null)
                    {
                        L.Warning("Could not find UIFixes.MultiSelectItem.Context");
                        return Il2CppSystem.Threading.Tasks.Task.CompletedTask;
                    }
                    var multiSelectItem = itemContext.Item;
                    if (multiSelectItem is not IFoldable)
                    {
                        return Il2CppSystem.Threading.Tasks.Task.CompletedTask;
                    }

                    var tcs = new Il2CppSystem.Threading.Tasks.TaskCompletionSource<IResult>();
                    ItemUiContext.Instance.FoldItemWithDelay(multiSelectItem, itemContext, new Action<IResult>(tcs.SetResult));
                    return tcs.Task;
                },
                foldableItem.Folded ? EItemInfoButton.Unfold : EItemInfoButton.Fold,
                false,
                __instance.ItemUiContext
            );
        }
        else
        {
            __instance.ItemUiContext.FoldItemWithDelay(__instance.Item, __instance.ItemContext);
        }
        return false;
    }
}
