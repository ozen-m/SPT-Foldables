using System.Reflection;
using EFT;
using EFT.InventoryLogic;
using EFT.UI.DragAndDrop;
using Foldables.Utils;
using SPTushonka.Reflection.Patching;

namespace Foldables.Patches.Operations;

/// <summary>
/// Unfold headphones when dragged into a helmet
/// </summary>
public class OnItemAddedPatch : ModulePatch
{
    private static readonly MongoID _helmetId = new("6ae86466726040b858086332");

    protected override MethodBase GetTargetMethod()
    {
        return typeof(GridItemView).GetMethod(nameof(GridItemView.OnItemAdded));
    }

    [PatchPostfix]
    protected static void Postfix(GridItemView __instance, AddItemEventArgs eventArgs)
    {
        if (
            eventArgs.Status != CommandStatus.Succeed
            || __instance.Item != eventArgs.To.Container.ParentItem // Only views the same as target
            || __instance.Item.Template.ParentId.GetValueOrDefault() != _helmetId // Only helmet
            || !eventArgs.Item.IsFoldableFolded() // Only folded
        )
        {
            return;
        }

        __instance.ItemUiContext.FoldItemWithDelay(eventArgs.Item, __instance.ItemContext, null, true);
    }
}
