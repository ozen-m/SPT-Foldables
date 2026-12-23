using System.Collections.Generic;
using Comfort.Common;
using Diz.LanguageExtensions;
using EFT.InventoryLogic;
using EFT.UI;
using Foldables.Models.Items;

namespace Foldables.Utils;

public static class ItemHelper
{
    public static bool IsFoldableFolded(this Item item)
    {
        return item is IFoldable { Folded: true };
    }

    public static void FoldItem(this Item item, Callback callback = null)
    {
        ItemUiContext.Instance.FoldItem(item, callback);
    }

    /// <summary>
    /// Fold item with delay. Delays only in raid
    /// </summary>
    public static void FoldItemWithDelay(this Item item, ItemContext itemContext = null, Callback callback = null, bool force = false)
    {
        ItemUiContext.Instance.FoldItemWithDelay(item, itemContext, callback, force);
    }

    /// <summary>
    /// Check if item is not empty before folding
    /// </summary>
    /// <param name="item"></param>
    /// <returns></returns>
    public static bool RequiresEmptyingBeforeFold(this Item item)
    {
        return item is IFoldable { Folded: false } && !item.IsEmptyNonLinq();
    }

    /// <summary>
    /// Move contained items to item's parent
    /// </summary>
    /// <param name="rootItem">The item whose contents will be spilled</param>
    /// <returns>True if possible/succeeded</returns>
    public static bool TryMoveContainedItemsToParent(this Item rootItem, InventoryController inventoryController, bool simulate = true)
    {
        if (rootItem is not CompoundItem compoundItem || rootItem.Parent.Container.ParentItem is InventoryEquipment)
        {
            // Do not move contents if item is equipped
            return false;
        }
        Stack<OperationResult> operations = new();

        // Fold IFoldable item when simulating.
        // When not simulating, it is assumed the item is already folded
        // THEN move items to parent (call to this happens after folding)
        if (simulate && rootItem is IFoldable)
        {
            var foldableComponent = rootItem.GetItemComponent<FoldableComponent>();
            if (foldableComponent != null)
            {
                var foldOp = ItemManipulator.Fold(foldableComponent, !foldableComponent.Folded, false);
                if (foldOp.Failed)
                {
                    return false;
                }
                operations.Push(foldOp);
            }
        }

        var succeeded = MoveContainerItems(rootItem, compoundItem.Grids, operations, inventoryController);
        if (!simulate && succeeded)
        {
            while (operations.TryPop(out var moveOp))
            {
                // Need to undo since we didn't simulate
                moveOp.Value.RollBack();
                _ = inventoryController.TryRunNetworkTransaction(moveOp);
            }
        }
        else
        {
            while (operations.TryPop(out var moveOp))
            {
                moveOp.Value.RollBack();
            }
        }

        return succeeded;
    }

    public static bool IsEmptyNonLinq(this Item item)
    {
        if (item is not CompoundItem compoundItem)
        {
            return true;
        }

        foreach (var grid in compoundItem.Grids)
        {
            if (grid.ItemCollection.Count > 0)
            {
                return false;
            }
        }
        return true;
    }

    public static void PlayFoldSound(this Item item)
    {
        if (item is IFoldable)
        {
            if (item is Headphones)
            {
                Singleton<GUISounds>.Instance.PlayItemSound(item.ItemSound, EInventorySoundType.use);
                return;
            }
            Singleton<GUISounds>.Instance.PlayUISound(EUISoundType.TacticalClothingApply);
            return;
        }
        Singleton<GUISounds>.Instance.PlayUISound(EUISoundType.MenuStock);
    }

    public static bool IsFolding(this Item item, ItemController controller)
    {
        foreach (var activeEvent in controller.ActiveEvents)
        {
            if (activeEvent is LoadMagazineEventArgs loadEvent && loadEvent.TargetItem == item)
            {
                return true;
            }
        }
        return false;
    }

    private static bool MoveContainerItems(
        Item rootItem,
        Grid[] grids,
        Stack<OperationResult> operations,
        InventoryController inventoryController
    )
    {
        var containedItems = new Stack<Item>();
        var targets = new Il2CppSystem.Collections.Generic.List<CompoundItem>(1);
        foreach (var grid in grids)
        {
            // Stackable items merge to existing stacks
            while (grid.ItemCollection.Count > 0)
            {
                foreach (var item in grid.ItemCollection.ItemsList)
                {
                    containedItems.Push(item);
                }
                while (containedItems.TryPop(out var containedItem))
                {
                    targets.Clear();
                    targets.Add(rootItem.Parent.Container.ParentItem as CompoundItem);
                    var moveResult = ItemManipulator.QuickFindAppropriatePlace(
                        containedItem,
                        inventoryController,
                        targets,
                        ItemManipulator.EMoveItemOrder.MoveToAnotherSide,
                        false // Do not simulate since the next result depends on the last
                    );
                    if (moveResult.Failed)
                    {
                        return false;
                    }
                    operations.Push(moveResult);
                }
            }
        }
        return true;
    }
}
