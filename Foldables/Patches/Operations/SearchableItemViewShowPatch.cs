using System.Reflection;
using EFT.UI.DragAndDrop;
using Foldables.Utils;
using SPTushonka.Reflection.Patching;

namespace Foldables.Patches.Operations;

/// <summary>
/// Prevent from opening the grid when item is folded in SearchableSlotView
/// </summary>
public class SearchableItemViewShowPatch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
#pragma warning disable SPT0001
        // Oddly still runs despite the warning
        return typeof(SearchableItemView).GetMethod(nameof(SearchableItemView.ShowGrids));
#pragma warning restore SPT0001
    }

    [PatchPrefix]
    protected static bool Prefix(SearchableItemView __instance)
    {
        if (__instance._item.IsFoldableFolded())
        {
            return false;
        }
        return true;
    }
}
