using System.Reflection;
using EFT.UI.DragAndDrop;
using Foldables.Utils;
using SPTushonka.Reflection.Patching;
using UnityEngine;

namespace Foldables.Patches.Sizes;

public class UpdateScalePatch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return typeof(ItemView).GetMethod(nameof(ItemView.UpdateScale));
    }

    [PatchPostfix]
    protected static void Postfix(ItemView __instance)
    {
        if (!__instance.Item.IsFoldableFolded() || __instance is SlotItemView)
        {
            return;
        }

        // Thanks Tyfon!
        var itemViewSizeDelta = __instance.RectTransform.sizeDelta;
        var sizeDelta = __instance.MainImage.rectTransform.sizeDelta;
        var x = sizeDelta.x;
        var y = sizeDelta.y;

        // Calculate scale and multiply to preserve aspect ratio
        var scale =
            __instance.ItemRotation == ItemRotation.Horizontal
                ? Mathf.Min(itemViewSizeDelta.x / x, itemViewSizeDelta.y / y)
                : Mathf.Min(itemViewSizeDelta.y / x, itemViewSizeDelta.x / y);
        __instance.MainImage.rectTransform.sizeDelta = new Vector2(x * scale, y * scale);
    }
}
