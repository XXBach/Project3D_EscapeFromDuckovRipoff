using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Gắn lên object sở hữu một Inventory: Player (balo), HideoutStash, Enemy, LootContainer.
/// Tạo Inventory từ InventoryConfig ở Awake.
/// </summary>
public class InventoryOwner : MonoBehaviour
{
    [System.Serializable]
    public struct StartingItem
    {
        public ItemIdentifier _item;
        public int _amount;
    }

    [SerializeField] private InventoryConfig _config;
    [Tooltip("Bật cho balo của người chơi: panel trái, đồng bộ cân nặng")]
    [SerializeField] private bool _isPlayerBackpack;
    [Tooltip("Bật cho inventory trang bị của người chơi (3 ô: súng chính, súng phụ, cận chiến)")]
    [SerializeField] private bool _isPlayerEquipment;
    [SerializeField] private List<StartingItem> _startingItems = new List<StartingItem>();

    [Header("Lưu / Tải (để trống Save Id = không lưu)")]
    [Tooltip("vd: backpack, stash. Xác enemy KHÔNG được lưu nên để trống")]
    [SerializeField] private string _saveId;
    [SerializeField] private ItemDatabase _itemDatabase;

    private CharacterDataManager _character;
    public CharacterDataManager Character => _character;
    private bool _dirty;

    /// <summary>Balo / trang bị của người chơi, để script khác (súng, UI) truy cập nhanh.</summary>
    public static InventoryOwner PlayerBackpack { get; private set; }
    public static InventoryOwner PlayerEquipment { get; private set; }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetStatics() { PlayerBackpack = null; PlayerEquipment = null; }

    public Inventory Inventory { get; private set; }
    public bool IsPlayerBackpack => _isPlayerBackpack;
    public bool IsPlayerEquipment => _isPlayerEquipment;
    private bool IsPersistent => !string.IsNullOrEmpty(_saveId);

    private void Awake()
    {
        if (_config == null) Debug.LogWarning("InventoryOwner: chưa gán InventoryConfig", this);
        Inventory = _config != null ? new Inventory(_config) : new Inventory();

        if (_isPlayerBackpack) PlayerBackpack = this;
        if (_isPlayerEquipment) PlayerEquipment = this;
        if (_isPlayerBackpack || _isPlayerEquipment) _character = GetComponent<CharacterDataManager>();

        bool loaded = IsPersistent && InventorySaveSystem.TryLoad(_saveId, Inventory, _itemDatabase);
        if (!loaded) AddStartingItems();
    }

    private void Start() => SyncWeight();

    private void OnEnable() => Bus<InventoryChanged>.OnEvent += HandleInventoryChanged;

    private void OnDisable()
    {
        Bus<InventoryChanged>.OnEvent -= HandleInventoryChanged;
        SaveIfDirty();
    }

    private void OnApplicationQuit() => SaveIfDirty();

    private void LateUpdate() => SaveIfDirty();     // gom nhiều thay đổi trong 1 frame thành 1 lần ghi file

    /// <summary>Dùng khi enemy chết: túi loot nhận NGUYÊN inventory của enemy (cùng instance, không copy).</summary>
    public void SetInventory(Inventory inventory)
    {
        Inventory = inventory;
    }

    private void AddStartingItems()
    {
        foreach (StartingItem s in _startingItems)
        {
            if (s._item == null || s._amount <= 0) continue;
            Inventory.AddItem(new ItemInstance(s._item, s._amount, 1f));
        }
    }

    private void HandleInventoryChanged(InventoryChanged e)
    {
        if (e._inventory != Inventory) return;
        if (_isPlayerBackpack || _isPlayerEquipment) SyncWeight();
        if (IsPersistent) _dirty = true;
    }

    // Cân nặng nhân vật = balo + trang bị đang mang (không tính stash và xác enemy)
    private void SyncWeight()
    {
        if (!(_isPlayerBackpack || _isPlayerEquipment) || _character == null) return;

        float total = 0f;
        if (PlayerBackpack != null && PlayerBackpack.Inventory != null) total += PlayerBackpack.Inventory.GetCurrentWeight();
        if (PlayerEquipment != null && PlayerEquipment.Inventory != null) total += PlayerEquipment.Inventory.GetCurrentWeight();
        _character.SetCurrentWeight(total);
    }

    private void OnDestroy()
    {
        if (PlayerBackpack == this) PlayerBackpack = null;
        if (PlayerEquipment == this) PlayerEquipment = null;
    }

    private void SaveIfDirty()
    {
        if (!_dirty || !IsPersistent || Inventory == null) return;
        _dirty = false;
        InventorySaveSystem.Save(_saveId, Inventory);
    }

    [ContextMenu("Delete Save File")]
    private void DeleteSave() => InventorySaveSystem.Delete(_saveId);
}