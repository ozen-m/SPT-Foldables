using System.Reflection;
using Diz.LanguageExtensions;
using EFT.InventoryLogic;
using Foldables.Models.Items;
using SPTushonka.Reflection.Patching;

namespace Foldables.Patches.Sizes;

public class ResizeHelperPatch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return typeof(ItemManipulator).GetMethod(nameof(ItemManipulator.Resize_Helper));
    }

    [PatchPrefix]
    public static bool Prefix(
        Item item,
        ItemAddress location,
        ItemManipulator.EResizeAction resizeAction,
        bool backwards,
        bool simulate,
        ref OperationResult<ResizeResult> __result
    )
    {
        if (item is not IFoldable)
        {
            return true;
        }

        if (location is OwnerItself)
        {
            __result = new ResizeResult(item, location, resizeAction, null, default(NoContainerResizeResult));
            return false;
        }

        if (item is CompoundItem compoundItem && item.CurrentAddress is GridItemAddress)
        {
            var cellSize = compoundItem.CalculateCellSize();
            var resized = resizeAction switch
            {
                ItemManipulator.EResizeAction.Unfold => compoundItem.GetSizeAfterFolding(
                    location,
                    item.GetItemComponent<FoldableComponent>(),
                    folded: false
                ),
                ItemManipulator.EResizeAction.Fold => compoundItem.GetSizeAfterFolding(
                    location,
                    item.GetItemComponent<FoldableComponent>(),
                    folded: true
                ),
                ItemManipulator.EResizeAction.Removal => compoundItem.GetSizeAfterDetachment(location, item),
                ItemManipulator.EResizeAction.Addition => compoundItem.GetSizeAfterAttachment(location, item),
                _ => compoundItem.CalculateCellSize(),
            };
            var oldSize = backwards ? resized : cellSize;
            var newSize = backwards ? cellSize : resized;
            var operationResult = ItemManipulator.Resize(compoundItem, oldSize, newSize, simulate);
            if (!operationResult.Succeeded)
            {
                __result = new ItemManipulator.ResizeError(item, compoundItem, location, newSize);
                return false;
            }
            __result = new ResizeResult(item, location, resizeAction, simulate ? null : [compoundItem], operationResult.Value);
            return false;
        }
        return true;
    }
}
