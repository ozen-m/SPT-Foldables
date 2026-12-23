using System.Reflection;
using EFT.UI.DragAndDrop;
using Foldables.Models.Items;
using Il2CppSystem;
using SPTushonka.Reflection.Il2Cpp;
using SPTushonka.Reflection.Patching;

namespace Foldables.Patches.Mappings;

/// <summary>
/// Add custom foldable classes to ItemType
/// </summary>
public class GetItemTypePatch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return typeof(ItemViewFactory).GetMethod(nameof(ItemViewFactory.GetItemType));
    }

    [PatchPrefix]
    protected static bool Prefix(Type itemType, ref EItemType __result)
    {
        if (typeof(FoldableBackpack).ToIl2Cpp().IsAssignableFrom(itemType))
        {
            __result = EItemType.Backpack;
            return false;
        }
        if (typeof(FoldableVest).ToIl2Cpp().IsAssignableFrom(itemType))
        {
            __result = EItemType.Equipment;
            return false;
        }
        if (typeof(FoldableHeadphones).ToIl2Cpp().IsAssignableFrom(itemType))
        {
            __result = EItemType.Equipment;
            return false;
        }
        if (typeof(FoldableHelmetHeadSet).ToIl2Cpp().IsAssignableFrom(itemType))
        {
            __result = EItemType.Equipment;
            return false;
        }
        return true;
    }
}
