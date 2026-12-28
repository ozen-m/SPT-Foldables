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
public class CallToFoldItemPatch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return typeof(ItemUiContext).GetMethod(nameof(ItemUiContext.FoldItem));
    }

    [PatchPrefix]
    protected static bool Prefix(ItemUiContext __instance, Item item)
    {
        if (item is not IFoldable foldableItem)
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
                __instance
            );
        }
        else
        {
            __instance.FoldItemWithDelay(item, __instance.CurrentItemContext);
        }
        return false;
    }
}
