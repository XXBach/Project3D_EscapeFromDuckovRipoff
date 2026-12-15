using UnityEngine;

/// <summary>Model của một container. Mọi thao tác sửa dữ liệu đều phát Bus&lt;InventoryChanged&gt;.</summary>
public class Inventory
{
    private readonly InventoryConfig _inventoryConfig;
    private readonly ItemInstance[] _items;

    public InventoryConfig InventoryConfig => _inventoryConfig;
    public int Size => _items.Length;

    public Inventory(InventoryConfig inventoryConfig)
    {
        _inventoryConfig = inventoryConfig;
        _items = new ItemInstance[inventoryConfig != null ? Mathf.Max(0, inventoryConfig.InventorySize) : 0];
    }
    public Inventory() : this(null) { }

    // ------------------------------------------------------------------ Đọc
    public bool IsValidIndex(int index) => index >= 0 && index < _items.Length;

    /// <summary>Chỉ để ĐỌC. Đừng sửa phần tử trực tiếp (sẽ không có event). Dùng SetSlot/TakeItem/AddItem.</summary>
    public ItemInstance[] GetItems() => _items;

    public ItemInstance GetItemAt(int index) => IsValidIndex(index) ? _items[index] : null;

    public bool IsEmpty()
    {
        for (int i = 0; i < _items.Length; i++) if (_items[i] != null) return false;
        return true;
    }

    public float GetCurrentWeight()
    {
        float total = 0f;
        for (int i = 0; i < _items.Length; i++)
            if (_items[i] != null) total += _items[i].GetTotalWeight();
        return total;
    }

    /// <summary>Ô index có nhận được item này không (theo bộ lọc Category của config).</summary>
    public bool CanPlace(int index, ItemInstance item)
    {
        if (!IsValidIndex(index) || item == null || item.Definition == null) return false;
        if (_inventoryConfig == null) return true;

        Category filter = _inventoryConfig.GetSlotFilter(index);
        if (filter != Category.None && item.Definition.ItemCategory != filter) return false;

        switch (_inventoryConfig.GetSlotType(index))
        {
            case EquipSlotType.Firearm: return item.Definition is FireArmsBaseStats;
            case EquipSlotType.Melee: return item.Definition is MeleeBaseStats;
            case EquipSlotType.HeadArmor: return item.Definition is ArmorStats h && h.Zone == HitZoneType.Head;
            case EquipSlotType.BodyArmor: return item.Definition is ArmorStats b && b.Zone == HitZoneType.Body;
            default: return true;
        }
    }

    /// <summary>Số lượng tối đa của loại item này còn thêm được theo giới hạn cân nặng.</summary>
    public int GetAddableAmount(ItemIdentifier def)
    {
        if (def == null) return 0;
        if (_inventoryConfig == null || !_inventoryConfig.IsWeightBased || def.ItemWeight <= 0f) return int.MaxValue;
        float free = _inventoryConfig.MaxWeight - GetCurrentWeight();
        if (free <= 0f) return 0;
        return Mathf.FloorToInt(free / def.ItemWeight + 0.0001f);
    }

    public bool WouldExceedWeight(float weightDelta)
    {
        if (_inventoryConfig == null || !_inventoryConfig.IsWeightBased) return false;
        return GetCurrentWeight() + weightDelta > _inventoryConfig.MaxWeight + 0.0001f;
    }

    /// <summary>Tổng số lượng của một loại item trong inventory (cộng mọi stack).</summary>
    public int CountItem(ItemIdentifier def)
    {
        if (def == null) return 0;
        int total = 0;
        for (int i = 0; i < _items.Length; i++)
            if (_items[i] != null && _items[i].Definition == def) total += _items[i].Stack;
        return total;
    }

    // ------------------------------------------------------------------ Ghi
    public void NotifyChanged(int index)
    {
        Bus<InventoryChanged>.Raise(new InventoryChanged(this, index));
    }

    /// <summary>Ghi đè ô (null = xóa). Không kiểm tra luật; luật nằm ở InventoryTransferService.</summary>
    public void SetSlot(int index, ItemInstance item)
    {
        if (!IsValidIndex(index)) { Debug.LogError("Inventory.SetSlot: index ngoài phạm vi"); return; }
        _items[index] = item;
        NotifyChanged(index);
    }

    /// <summary>Đặt item vào ô, CHỈ khi ô đang trống và qua bộ lọc.</summary>
    public bool PlaceItem(int index, ItemInstance item)
    {
        if (!IsValidIndex(index) || _items[index] != null || !CanPlace(index, item)) return false;
        SetSlot(index, item);
        return true;
    }

    /// <summary>
    /// Trừ 'amount' món của một loại item (lấy từ stack cuối về đầu). Trả về số lượng thực sự đã trừ.
    /// Dùng cho reload: trừ đạn khỏi balo.
    /// </summary>
    public int RemoveItem(ItemIdentifier def, int amount)
    {
        if (def == null || amount <= 0) return 0;
        int remaining = amount;
        for (int i = _items.Length - 1; i >= 0 && remaining > 0; i--)
        {
            ItemInstance slot = _items[i];
            if (slot == null || slot.Definition != def) continue;
            int take = Mathf.Min(slot.Stack, remaining);
            slot.SetStack(slot.Stack - take);
            remaining -= take;
            if (slot.Stack <= 0) SetSlot(i, null);
            else NotifyChanged(i);
        }
        return amount - remaining;
    }

    /// <summary>Lấy item ra khỏi ô (ô thành trống).</summary>
    public ItemInstance TakeItem(int index)
    {
        if (!IsValidIndex(index) || _items[index] == null) return null;
        ItemInstance item = _items[index];
        SetSlot(index, null);
        return item;
    }

    /// <summary>
    /// Thêm vào ô phù hợp đầu tiên: gộp stack cùng loại chưa đầy trước, rồi mới tới ô trống.
    /// Tôn trọng giới hạn cân nặng và bộ lọc. Trừ số đã nhét khỏi item.Stack.
    /// Trả về số lượng KHÔNG nhét vừa (0 = nhét hết).
    /// </summary>
    public int AddItem(ItemInstance item)
    {
        if (item == null || item.Definition == null || item.Stack <= 0) return 0;

        ItemIdentifier def = item.Definition;
        int toPlace = Mathf.Min(item.Stack, GetAddableAmount(def));
        int remaining = toPlace;

        // 1. Gộp vào stack cùng loại chưa đầy
        if (def.IsStackable)
        {
            for (int i = 0; i < _items.Length && remaining > 0; i++)
            {
                ItemInstance slot = _items[i];
                if (slot == null || !slot.CanStackWith(item)) continue;
                int moved = Mathf.Min(slot.FreeSpace, remaining);
                if (moved <= 0) continue;
                slot.SetStack(slot.Stack + moved);
                remaining -= moved;
                NotifyChanged(i);
            }
        }

        // 2. Ô trống (tách thành nhiều stack nếu vượt MaxStack)
        for (int i = 0; i < _items.Length && remaining > 0; i++)
        {
            if (_items[i] != null || !CanPlace(i, item)) continue;
            int put = Mathf.Min(item.MaxStack, remaining);
            _items[i] = new ItemInstance(def, put, item.Durability);
            remaining -= put;
            NotifyChanged(i);
        }

        item.SetStack(item.Stack - (toPlace - remaining));
        return item.Stack;
    }
}