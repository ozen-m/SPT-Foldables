using System;
using System.Reflection;
using Comfort.Common;
using EFT;
using EFT.Communications;
using EFT.InventoryLogic;
using EFT.UI;
using Foldables.Models.Items;
using Foldables.Utils;
using SPTushonka.Reflection.Patching;

namespace Foldables.Patches.Operations.InRaid;

/// <summary>
/// Add actions for foldable items in raid
/// </summary>
public class GetActionsPatch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return typeof(InteractionContextHelper).GetMethod(nameof(InteractionContextHelper.GetAvailableInteractionState));
    }

    [PatchPostfix]
    protected static void Postfix(GamePlayerOwner owner, Item rootItem, string lootItemName, ref AvailableInteractionState __result)
    {
        if (rootItem is not IFoldable foldableItem || !ItemManipulator.CanFold(rootItem, out var foldableComponent))
        {
            return;
        }

        var controller = owner.Player.InventoryController;
        var isExamined = controller.Examined(rootItem);

        __result.Actions.Add(
            new InteractionAction
            {
                Name = foldableItem.Folded ? "Unfold" : "Fold",
                TargetName = isExamined ? lootItemName : "Unknown item".Localized(),
                Action = new Action(() =>
                {
                    if (owner.Player.CurrentState is not IdlePlayerState)
                    {
                        NotificationManager.DisplayWarningNotification("Cannot fold the item while moving".Localized());
                        return;
                    }

                    if (foldableItem.FoldingTime > 0f)
                    {
                        // Simulate folding in raid by using PlantStateClass
                        var foldingResult = ItemManipulator.Fold(foldableComponent, !foldableComponent.Folded, false);
                        owner.Player.CurrentManagedState.Plant(
                            true,
                            false,
                            foldableItem.FoldingTime,
                            (successful) =>
                            {
                                // Might appear that the operation failed (due to delay in callback) so do not simulate
                                if (successful)
                                {
                                    _ = controller.TryRunNetworkTransaction(
                                        foldingResult,
                                        (_) =>
                                        {
                                            // "Take" action missing unless forced to update interactions
                                            owner.InteractionsChangedHandler();
                                        }
                                    );
                                    rootItem.PlayFoldSound();
                                }
                                else
                                {
                                    foldingResult.Value.RollBack();
                                }
                            }
                        );
                    }
                    else
                    {
                        // No delay, use PickUpState
                        rootItem.FoldItem(
                            new Action<IResult>(result =>
                            {
                                if (result.Succeed)
                                {
                                    owner.Player.CurrentManagedState.Pickup(
                                        true,
                                        () =>
                                        {
                                            owner.Player.UpdateInteractionCast();
                                            if (owner.Player.CurrentState is PickUpState pickupStateClass)
                                            {
                                                pickupStateClass.Pickup(false, null);
                                            }
                                        }
                                    );
                                }
                            })
                        );
                    }
                }),
                Disabled = rootItem.RequiresEmptyingBeforeFold(),
            }
        );

        if (foldableItem.Folded)
        {
            foreach (var action in __result.Actions)
            {
                if (action.Name == "Search")
                {
                    action.Disabled = true;
                }
            }
            __result.SetIsFolded(true);
        }
    }
}
