using UnityEngine;

[System.Serializable]
public class ItemInstanceData
{
    public ItemIdentifier _itemIdentifier;
    public int _currentStack;
    public float _currentDurability;   // 0..1
}

public class ItemInstance
{
    private readonly ItemInstanceData _itemInstanceData;
    public ItemInstanceData ItemInstanceData => _itemInstanceData;

    public ItemIdentifier Definition => _itemInstanceData._itemIdentifier;
    public int Stack => _itemInstanceData._currentStack;
    public float Durability
    {
        get => _itemInstanceData._currentDurability;
        set => _itemInstanceData._currentDurability = value;
    }

    public ItemInstance(ItemIdentifier itemIdentifier, int currentStack, float currentDurability = 1f)
    {
        _itemInstanceData = new ItemInstanceData
        {
            _itemIdentifier = itemIdentifier,
            _currentStack = currentStack,
            _currentDurability = currentDurability
        };
    }
    public ItemInstance(ItemInstanceData itemInstanceData) { _itemInstanceData = itemInstanceData; }
    public ItemInstance() : this(null, 0, 1f) { }

    public int MaxStack
    {
        get
        {
            if (Definition == null || !Definition.IsStackable) return 1;
            return Mathf.Max(1, Definition.MaxStackSize);
        }
    }
    public int FreeSpace => Mathf.Max(0, MaxStack - Stack);

    public bool CanStackWith(ItemInstance other)
    {
        return other != null && Definition != null && Definition == other.Definition && Definition.IsStackable;
    }

    public void SetStack(int value) => _itemInstanceData._currentStack = Mathf.Max(0, value);

    /// <summary>Tách ra 'amount' món sang một ItemInstance mới, trừ khỏi stack hiện tại. Trả null nếu amount &lt;= 0.</summary>
    public ItemInstance Split(int amount)
    {
        amount = Mathf.Clamp(amount, 0, Stack);
        if (amount <= 0) return null;
        var part = new ItemInstance(Definition, amount, Durability);
        SetStack(Stack - amount);
        return part;
    }

    public float GetTotalWeight()
    {
        if (Definition == null) return 0f;
        return Definition.ItemWeight * Stack;
    }
}
