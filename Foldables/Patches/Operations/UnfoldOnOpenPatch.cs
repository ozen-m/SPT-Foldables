using System;
using System.Reflection;
using Comfort.Common;
using EFT.InventoryLogic;
using EFT.UI;
using Foldables.Utils;
using SPTushonka.Reflection.Patching;

namespace Foldables.Patches.Operations;

/// <summary>
/// Unfold on opening a folded item
/// </summary>
public class ContextInteractionsPatches : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return typeof(ItemUiContext).GetMethod(nameof(ItemUiContext.OpenItem));
    }

    // Must happen before
    [PatchPrefix]
    public static bool Prefix(ItemUiContext __instance, CompoundItem item, ItemContext itemContext)
    {
        if (!item.IsFoldableFolded())
        {
            return true;
        }

        __instance.FoldItemWithDelay(
            item,
            itemContext,
            new Action<IResult>(
                (result) =>
                {
                    if (result.Succeed)
                    {
                        OpenItem(__instance, item, itemContext);
                    }
                }
            )
        );
        return false;
    }

    [PatchReverse]
    public static void OpenItem(ItemUiContext instance, CompoundItem item, ItemContext itemContext)
    {
        throw new NotImplementedException("ItemUiContext.OpenItem Stub");
    }
}
