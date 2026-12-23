using System.Reflection;
using EFT.UI;
using Foldables.Utils;
using SPTushonka.Reflection.Patching;

namespace Foldables.Patches.Operations;

public static class EquipmentBuildsScreenPatches
{
    public class EquipBuildPatch : ModulePatch
    {
        protected override MethodBase GetTargetMethod()
        {
            return typeof(EquipmentBuildsScreen).GetMethod(nameof(EquipmentBuildsScreen.ApplyBuild));
        }

        [PatchPostfix]
        protected static void Postfix(EquipmentBuildsScreen __instance)
        {
            UnfoldFoldedItemsOnEquip(__instance);
        }
    }

    public class SwapEquipmentPatch : ModulePatch
    {
        protected override MethodBase GetTargetMethod()
        {
            return typeof(EquipmentBuildsScreen).GetMethod(nameof(EquipmentBuildsScreen.SwapEquipment));
        }

        [PatchPostfix]
        protected static void Postfix(EquipmentBuildsScreen __instance)
        {
            UnfoldFoldedItemsOnEquip(__instance);
        }
    }

    private static void UnfoldFoldedItemsOnEquip(EquipmentBuildsScreen __instance)
    {
        foreach (var slots in __instance._realInventoryController.Inventory.Equipment._cachedSlots)
        {
            var item = slots.ContainedItem;
            if (item.IsFoldableFolded())
            {
                item.FoldItem();
            }
        }
    }
}
