using System.Reflection;
using EFT.UI.DragAndDrop;
using Foldables.Models.Items;
using SPTushonka.Reflection.Patching;

namespace Foldables.Patches.Sizes;

/// <summary>
/// Images when resized can extend past the item's cell size, disable raycast on them instead of messing with scaling
/// </summary>
public class ImageRaycastPatch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return typeof(ItemView).GetMethod(nameof(ItemView.NewItemView));
    }

    [PatchPostfix]
    protected static void Postfix(ItemView __instance)
    {
        if (__instance.Item is IFoldable)
        {
            __instance.MainImage.raycastTarget = false;
        }
    }
}
