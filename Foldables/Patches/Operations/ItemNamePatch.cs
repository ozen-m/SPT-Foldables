using System.Reflection;
using EFT;
using EFT.InventoryLogic;
using Foldables.Utils;
using SPTushonka.Reflection.Patching;

namespace Foldables.Patches.Operations;

/// <summary>
/// Add (Folded) to name
/// </summary>
public class ItemNamePatch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
#pragma warning disable SPT0002
        // In-lined in `EFT.UI.EquipItemWindow.CheckFilter()`, still runs for 14 direct calls
        return typeof(ItemFactory).GetMethod(nameof(ItemFactory.BriefItemName));
#pragma warning restore SPT0002
    }

    [PatchPostfix]
    protected static void Postfix(Item item, ref string __result)
    {
        if (item.IsFoldableFolded())
        {
            __result += " (Folded)".Localized();
        }
    }
}
