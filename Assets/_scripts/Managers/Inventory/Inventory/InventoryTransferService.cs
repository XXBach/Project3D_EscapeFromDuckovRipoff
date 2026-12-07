using UnityEngine;

public static class InventoryTransferService
{ 
    public static void TransferItem(Inventory sourceInventory, int sourceSlotIndex, Inventory targetInventory, int targetSlotIndex)
    {
        ItemInstance sourceItem = sourceInventory.GetItems()[sourceSlotIndex];
        ItemInstance targetItem = targetInventory.GetItems()[targetSlotIndex];
        if (sourceItem == null)
        {
            Debug.LogWarning("Source slot is empty. Cannot transfer item.");
            return;
        }
        if(sourceInventory == targetInventory && sourceSlotIndex == targetSlotIndex)
        {
            Debug.LogWarning("Source and target slots are the same. Cannot transfer item.");
            return;
        }
        if(targetInventory.InventoryConfig.IsWeightBased && targetInventory.InventoryConfig.MaxWeight < targetInventory.GetCurrentWeight() + sourceItem.ItemInstanceData._itemIdentifier.ItemWeight)
        {
            Debug.LogWarning("Target inventory cannot hold the item due to weight limit.");
            return;
        }
        if (targetItem == null)
        {
            targetInventory.AddItem(sourceItem, targetSlotIndex);
            sourceInventory.GetItems()[sourceSlotIndex] = null;
            Bus<InventoryChanged>.Raise(new InventoryChanged(sourceInventory, sourceSlotIndex));
            Bus<InventoryChanged>.Raise(new InventoryChanged(targetInventory, targetSlotIndex));
        }
        else if (sourceItem.ItemInstanceData._itemIdentifier == targetItem.ItemInstanceData._itemIdentifier)
        {
            int baseSourceStack = sourceItem.ItemInstanceData._currentStack;
            int baseTargetStack = targetItem.ItemInstanceData._currentStack;
            targetInventory.AddItem(sourceItem, targetSlotIndex);
            if (baseSourceStack != sourceItem.ItemInstanceData._currentStack)
            {
                Bus<InventoryChanged>.Raise(new InventoryChanged(sourceInventory, sourceSlotIndex));
            }
            if(baseTargetStack != targetItem.ItemInstanceData._currentStack)
            {
                Bus<InventoryChanged>.Raise(new InventoryChanged(targetInventory, targetSlotIndex));
            }
        }
        else
        {
            ItemInstance tempItemInstance = targetItem;
            targetInventory.GetItems()[targetSlotIndex] = sourceItem;
            sourceInventory.GetItems()[sourceSlotIndex] = tempItemInstance;
            Bus<InventoryChanged>.Raise(new InventoryChanged(sourceInventory, sourceSlotIndex));
            Bus<InventoryChanged>.Raise(new InventoryChanged(targetInventory, targetSlotIndex));
        }
    }
}
