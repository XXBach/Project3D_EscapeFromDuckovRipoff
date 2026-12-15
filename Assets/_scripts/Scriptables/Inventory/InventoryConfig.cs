using UnityEngine;

public enum EquipSlotType
{
    Any = 0,       // nhận mọi loại
    Firearm = 1,   // chỉ nhận FireArmsBaseStats (súng)
    Melee = 2,     // chỉ nhận MeleeBaseStats (cận chiến)
    HeadArmor = 3,   // chỉ nhận ArmorStats có Zone = Head
    BodyArmor = 4    // chỉ nhận ArmorStats có Zone = Body
}

[CreateAssetMenu(fileName = "InventoryConfig", menuName = "Scriptable Objects/InventoryConfig")]
public class InventoryConfig : ScriptableObject
{
    [Header("Inventory Config")]
    [SerializeField] private string _inventoryName;
    [SerializeField] private int _inventorySize;
    [SerializeField] private int _numberOfColumns;
    [SerializeField] private bool _isWeightBased;
    [SerializeField] private float _maxWeight;

    [Header("Slot Filters (cho ô trang bị, để trống = ô nào cũng nhận)")]
    [Tooltip("Phần tử i = Category mà ô i chấp nhận. None = nhận mọi loại.")]
    [SerializeField] private Category[] _slotFilters;
    [Tooltip("Phần tử i = loại vũ khí ô i chấp nhận (Firearm / Melee). Any = không giới hạn.")]
    [SerializeField] private EquipSlotType[] _slotTypes;
    [Tooltip("Nhãn hiển thị phía trên ô trang bị, vd: Súng chính, Súng phụ, Cận chiến")]
    [SerializeField] private string[] _slotLabels;

    public string InventoryName => _inventoryName;
    public int InventorySize => _inventorySize;
    public int NumberOfColumns => _numberOfColumns;
    public bool IsWeightBased => _isWeightBased;
    public float MaxWeight => _maxWeight;

    public Category GetSlotFilter(int index)
    {
        if (_slotFilters == null || index < 0 || index >= _slotFilters.Length) return Category.None;
        return _slotFilters[index];
    }

    public EquipSlotType GetSlotType(int index)
    {
        if (_slotTypes == null || index < 0 || index >= _slotTypes.Length) return EquipSlotType.Any;
        return _slotTypes[index];
    }

    public string GetSlotLabel(int index)
    {
        if (_slotLabels == null || index < 0 || index >= _slotLabels.Length) return string.Empty;
        return _slotLabels[index];
    }
}
