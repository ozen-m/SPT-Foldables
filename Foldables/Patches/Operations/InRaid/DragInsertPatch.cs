using System.Reflection;
using Diz.LanguageExtensions;
using EFT;
using EFT.UI.DragAndDrop;
using Foldables.Models;
using Foldables.Models.Items;
using Foldables.Utils;
using SPT.Reflection.Patching;

namespace Foldables.Patches.Operations.InRaid;

/// <summary>
/// Prevent inserting (by dragging) an item into a folding item's grid in-raid
/// </summary>
public class DragInsertPatch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return typeof(GridView).GetMethod(nameof(GridView.CanAccept));
    }

    [PatchPrefix]
    public static bool Prefix(GridView __instance, ref OperationResult operation)
    {
        if (
#pragma warning disable CS0618 // Type or member is obsolete
            !InGameStatus.InRaid
#pragma warning restore CS0618 // Type or member is obsolete
            || __instance.Grid.ParentItem is not IFoldable
            || !__instance.Grid.ParentItem.IsFolding(__instance._itemController)
        )
        {
            return true;
        }

        operation = BusyInsertError.New;
        return false;
    }
}
