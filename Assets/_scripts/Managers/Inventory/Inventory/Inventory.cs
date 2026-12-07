using UnityEngine;

public class Inventory
{
    [SerializeField] protected InventoryConfig _inventoryConfig;
    private ItemInstance[] _items;
    public InventoryConfig InventoryConfig => _inventoryConfig;
    public Inventory(InventoryConfig inventoryConfig)
    {
        _inventoryConfig = inventoryConfig;
        _items = new ItemInstance[_inventoryConfig.InventorySize];
    }
    public Inventory()
    {
        _inventoryConfig = null;
        _items = new ItemInstance[0];
    }
    public ItemInstance[] GetItems()
    {
        return _items;
    }
    public void SetItems(ItemInstance[] items)
    {
        _items = items;
    }
    public void AddItem(ItemInstance item)
    {
        for (int i = 0; i < _items.Length; i++)
        {
            if (_items[i] != null)
            {
                if ((_items[i].ItemInstanceData._currentStack < item.ItemInstanceData._itemIdentifier.MaxStackSize) && (item.ItemInstanceData._itemIdentifier == _items[i].ItemInstanceData._itemIdentifier))
                {
                    int remainingStack = item.ItemInstanceData._itemIdentifier.MaxStackSize - _items[i].ItemInstanceData._currentStack;
                    if(item.ItemInstanceData._currentStack < remainingStack)
                    {
                        _items[i].ItemInstanceData._currentStack += remainingStack;
                        item.ItemInstanceData._currentStack -= remainingStack;
                        if(item.ItemInstanceData._currentStack <= 0)
                        {
                            return;
                        }
                        else
                        {
                            continue;
                        }
                    }
                    else
                    {
                        continue;
                    }
                }
                else continue;
            }
            else
            {
                _items[i] = item;
                return;
            }
        }
    }
    public void AddItem(ItemInstance item, int index)
    {
        if (index < 0 || index >= _items.Length)
        {
            Debug.LogError("Index out of bounds");
            return;
        }
        else if(_items[index] != null)
        {
            Debug.LogError("Slot is already occupied");
            return;
        }

        if ((_items[index].ItemInstanceData._currentStack < item.ItemInstanceData._itemIdentifier.MaxStackSize) && (item.ItemInstanceData._itemIdentifier == _items[index].ItemInstanceData._itemIdentifier))
        {
            int remainingStack = item.ItemInstanceData._itemIdentifier.MaxStackSize - _items[index].ItemInstanceData._currentStack;
            if (item.ItemInstanceData._currentStack < remainingStack)
            {
                _items[index].ItemInstanceData._currentStack += remainingStack;
                item.ItemInstanceData._currentStack -= remainingStack;
                return;
            }
            return;
        }
        else _items[index] = item;
    }
    public ItemInstance GetItem(ItemInstance item)
    {
        for (int i = 0; i < _items.Length; i++)
        {
            if (_items[i] == item)
            {
                _items[i] = null;
                return item;
            }
        }
        return null;
    }
    public ItemInstance GetItem(int index)
    {
        if (index < 0 || index >= _items.Length)
        {
            Debug.LogError("Index out of bounds");
            return null;
        }
        ItemInstance item = _items[index];
        _items[index] = null;
        return item;
    }
    public float GetCurrentWeight()
    {
        float totalWeight = 0;
        foreach (ItemInstance item in _items)
        {
            if (item != null)
            {
                totalWeight += item.GetTotalWeight();
            }
        }
        return totalWeight;
    }
}
