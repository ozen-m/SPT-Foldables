using System.Reflection;
using EFT.InventoryLogic;
using EFT.UI.DragAndDrop;
using Foldables.Utils;
using SPTushonka.Reflection.Patching;

namespace Foldables.Patches.Operations;

/// <summary>
/// Unfold when equipping items
/// </summary>
public static class UnfoldOnEquipPatches
{
    public class OnAddToSlotViewPatch : ModulePatch
    {
        protected override MethodBase GetTargetMethod()
        {
            return typeof(SlotView).GetMethod(nameof(SlotView.OnAddToSlot));
        }

        [PatchPostfix]
        protected static void Postfix(SlotView __instance, Item item, AddItemEventArgs args)
        {
            TryUnfoldOnEquip(__instance, item, args);
        }
    }

    /// <summary>
    /// SearchableSlotView.OnAddToSlot inlines call to SlotView.OnAddToSlot
    /// </summary>
    public class OnAddToSearchableSlotViewPatch : ModulePatch
    {
        protected override MethodBase GetTargetMethod()
        {
            return typeof(SearchableSlotView).GetMethod(nameof(SearchableSlotView.OnAddToSlot));
        }

        [PatchPostfix]
        protected static void Postfix(SearchableSlotView __instance, Item item, AddItemEventArgs args)
        {
            TryUnfoldOnEquip(__instance, item, args);
        }
    }

    private static void TryUnfoldOnEquip(SlotView slotView, Item item, AddItemEventArgs args)
    {
        if (
            args.Status != CommandStatus.Succeed
            || !item.IsFoldableFolded()
            || slotView is ModSlotView /*ModSlotView conflicts with OnItemAddedPatch*/
        )
        {
            return;
        }

        if (item is Headphones)
        {
            slotView.ItemUiContext.FoldItemWithDelay(item, slotView.ParentItemContext, force: true);
            return;
        }
        slotView.ItemUiContext.FoldItemWithDelay(item, slotView.ParentItemContext);
    }
}
