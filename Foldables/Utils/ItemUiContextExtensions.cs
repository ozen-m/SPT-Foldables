using System.Threading;
using System.Threading.Tasks;
using Comfort.Common;
using EFT;
using EFT.Communications;
using EFT.InventoryLogic;
using EFT.UI;
using Foldables.Models.Items;
using HarmonyLib;
using UnityEngine;

#pragma warning disable CS0618 // Type or member is obsolete

namespace Foldables.Utils;

public static class ItemUiContextExtensions
{
    private static readonly AccessTools.FieldRef<ItemUiContext, InventoryController> _inventoryControllerField = AccessTools.FieldRefAccess<
        ItemUiContext,
        InventoryController
    >("_inventoryController");

    private static CancellationTokenSource _foldingCts;

    public static bool IsFolding => _foldingCts != null;

    /// <summary>
    /// <see cref="ItemUiContext.FoldItem"/> with callback
    /// </summary>
    public static void FoldItem(
        this ItemUiContext itemUiContext,
        Item item,
        Callback callback,
        InventoryController inventoryController = null /*Is this really necessary*/
    )
    {
        if (!ItemManipulator.CanFold(item, out var foldableComponent))
        {
            return;
        }
        item.PlayFoldSound();
        var foldEvent = ItemManipulator.Fold(foldableComponent, !foldableComponent.Folded, true);
        inventoryController ??= _inventoryControllerField(itemUiContext);
        _ = inventoryController.TryRunNetworkTransaction(foldEvent, callback);
    }

    /// <summary>
    /// Fold Item with Delay. Delays only in raid
    /// </summary>
    public static void FoldItemWithDelay(
        this ItemUiContext itemUiContext,
        Item item,
        ItemContext itemContext = null,
        Callback callback = null,
        bool force = false
    )
    {
        if (item is not IFoldable foldableItem)
        {
            itemUiContext.FoldItem(item, callback);
            return;
        }

        // Close the "open" grid window when folding item
        itemContext?.CloseDependentWindows();

        if (!InGameStatus.InRaid || foldableItem.FoldingTime <= 0f)
        {
            // If to fold but not empty, ask if player wants to spill container contents
            if (item.RequiresEmptyingBeforeFold())
            {
                _ = HandleNonEmptyFoldingAsync(itemUiContext, item, 0f, callback);
            }
            else
            {
                itemUiContext.FoldItem(item, callback);
            }

            return;
        }

        var inventoryController = _inventoryControllerField(itemUiContext);
        inventoryController.StopProcesses();
        StopFolding();
        _foldingCts = force ? null : new CancellationTokenSource();
        _ = FoldingDelayAsync(
            item,
            foldableItem.FoldingTime,
            inventoryController,
            itemUiContext,
            callback,
            force ? CancellationToken.None : _foldingCts.Token
        );
    }

    private static async Task HandleNonEmptyFoldingAsync(
        ItemUiContext itemUiContext,
        Item item,
        float delaySeconds,
        Callback callback = null,
        InventoryController inventoryController = null,
        CancellationToken token = default
    )
    {
        inventoryController ??= _inventoryControllerField(itemUiContext);
        if (
            item.TryMoveContainedItemsToParent(inventoryController)
            && (!Foldables.ShowSpillDialog.Value || await itemUiContext.ShowSpillAndFoldDialogAsync(item))
        )
        {
            if (delaySeconds > 0f && !await FoldingEventAsync(item, delaySeconds, inventoryController, callback, token))
            {
                return;
            }

            callback += (result) =>
            {
                if (result.Succeed)
                {
                    item.TryMoveContainedItemsToParent(inventoryController, false);
                }
            };
            itemUiContext.FoldItem(item, callback);
        }
        else
        {
            NotificationManager.DisplayWarningNotification("Cannot fold the container with items inside".Localized());
            callback?.Fail("Cannot fold the container with items inside");
        }
    }

    private static async Task<bool> ShowSpillAndFoldDialogAsync(this ItemUiContext itemUiContext, Item item)
    {
        var inventoryController = _inventoryControllerField(itemUiContext);
        var itemName = inventoryController.Examined(item) ? item.ShortName : "Unknown item";
        var description = string.Format("Do you want to spill the contents of {0} and fold?".Localized(), itemName.Localized());

        return await itemUiContext.ShowMessageWindow(out _, description, null, true);
    }

    private static async Task FoldingDelayAsync(
        Item item,
        float seconds,
        InventoryController inventoryController,
        ItemUiContext itemUiContext,
        Callback callback = null,
        CancellationToken token = default
    )
    {
        // If to fold but not empty, ask if player wants to spill container contents
        if (item.RequiresEmptyingBeforeFold())
        {
            await HandleNonEmptyFoldingAsync(itemUiContext, item, seconds, callback, inventoryController, token);
        }
        else if (await FoldingEventAsync(item, seconds, inventoryController, callback, token))
        {
            itemUiContext.FoldItem(item, callback);
        }
    }

    private static async Task<bool> FoldingEventAsync(
        Item item,
        float seconds,
        InventoryController inventoryController,
        Callback callback = null,
        CancellationToken token = default
    )
    {
        // Use LoadMagazineEvent for our UI
        var parent = item.Parent.GetRootItem();
        var owner = item.Owner;
        var startFoldEvent = new LoadMagazineEventArgs(parent, item, 1, seconds, CommandStatus.Begin, owner);
        var stopFoldEvent = new LoadMagazineEventArgs(parent, item, 1, seconds, CommandStatus.Succeed, owner);
        inventoryController.RaiseLoadMagazineEvent(startFoldEvent);

        while (seconds > 0f)
        {
            await Task.Yield();
            seconds -= Time.deltaTime;

            if (token.IsCancellationRequested)
            {
                inventoryController.RaiseLoadMagazineEvent(stopFoldEvent);
                callback?.Fail("Folding was cancelled");
                return false;
            }
        }
        inventoryController.RaiseLoadMagazineEvent(stopFoldEvent);
        return true;
    }

    public static void StopFolding()
    {
        _foldingCts?.Cancel();
        _foldingCts?.Dispose();
        _foldingCts = null;
    }
}
