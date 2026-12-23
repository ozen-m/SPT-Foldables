using System;
using System.Reflection;
using System.Threading.Tasks;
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
                (itemContext) =>
                {
                    var multiSelectItem = itemContext.Item;
                    if (multiSelectItem is not IFoldable)
                    {
                        return Task.CompletedTask;
                    }

                    var tcs = new TaskCompletionSource<IResult>();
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
