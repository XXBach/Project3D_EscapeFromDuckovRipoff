using UnityEngine;

[System.Serializable]
public class ItemInstanceData
{
    public ItemIdentifier _itemIdentifier;
    public int _currentStack;
    public float _currentDurability;
}
public class ItemInstance
{
    [SerializeField] private ItemInstanceData _itemInstanceData;
    public ItemInstanceData ItemInstanceData => _itemInstanceData;
    public ItemInstance(ItemIdentifier itemIdentifier, int currentStack, float currentDurability)
    {
        _itemInstanceData = new ItemInstanceData
        {
            _itemIdentifier = itemIdentifier,
            _currentStack = currentStack,
            _currentDurability = currentDurability
        };
    }
    public ItemInstance(ItemInstanceData itemInstanceData)
    {
        _itemInstanceData = itemInstanceData;
    }
    public ItemInstance()
    {
        _itemInstanceData = new ItemInstanceData
        {
            _itemIdentifier = null,
            _currentStack = 0,
            _currentDurability = 1.0f
        };
    }
    public void StackItem(int amount)
    {
        if (_itemInstanceData._itemIdentifier == null) return;
        if (!_itemInstanceData._itemIdentifier.IsStackable) return;
        if(_itemInstanceData._currentStack + amount > _itemInstanceData._itemIdentifier.MaxStackSize)
        {
            Debug.LogError($"Cannot stack item {_itemInstanceData._itemIdentifier.ItemName} beyond its max stack size of {_itemInstanceData._itemIdentifier.MaxStackSize}");
            return;
        }
        _itemInstanceData._currentStack += amount;
    }
    public float GetTotalWeight()
    {
        if (_itemInstanceData._itemIdentifier == null) return 0f;
        return _itemInstanceData._itemIdentifier.ItemWeight * _itemInstanceData._currentStack;
    }
}
