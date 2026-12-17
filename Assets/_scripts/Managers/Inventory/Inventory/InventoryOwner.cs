using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Gắn lên object sở hữu một Inventory: Player (balo), HideoutStash, Enemy, LootContainer.
/// Tạo Inventory từ InventoryConfig ở Awake. KHÔNG tự lưu: chỉ ghi file khi SaveNow()/SaveAll() được gọi (checkpoint).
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
    [Tooltip("Bật cho inventory trang bị của người chơi")]
    [SerializeField] private bool _isPlayerEquipment;
    [SerializeField] private List<StartingItem> _startingItems = new List<StartingItem>();

    [Header("Lưu / Tải (để trống Save Id = không lưu)")]
    [Tooltip("vd: backpack, equipment, stash. Chỉ được GHI ở checkpoint (GameSceneLoader), không tự lưu. Rương loot / xác enemy để trống")]
    [SerializeField] private string _saveId;
    [SerializeField] private ItemDatabase _itemDatabase;

    private static readonly List<InventoryOwner> _persistentOwners = new List<InventoryOwner>();

    private CharacterDataManager _character;
    public CharacterDataManager Character => _character;

    /// <summary>Balo / trang bị của người chơi, để script khác (súng, UI) truy cập nhanh.</summary>
    public static InventoryOwner PlayerBackpack { get; private set; }
    public static InventoryOwner PlayerEquipment { get; private set; }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetStatics()
    {
        PlayerBackpack = null;
        PlayerEquipment = null;
        _persistentOwners.Clear();
    }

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
        if (IsPersistent) _persistentOwners.Add(this);
    }

    private void Start() => SyncWeight();

    private void OnEnable() => Bus<InventoryChanged>.OnEvent += HandleInventoryChanged;
    private void OnDisable() => Bus<InventoryChanged>.OnEvent -= HandleInventoryChanged;   // không lưu ở đây nữa

    private void OnDestroy()
    {
        _persistentOwners.Remove(this);
        if (PlayerBackpack == this) PlayerBackpack = null;
        if (PlayerEquipment == this) PlayerEquipment = null;
    }

    // ------------------------------------------------------------------ Lưu (chỉ gọi ở checkpoint)
    public void SaveNow()
    {
        if (!IsPersistent || Inventory == null) return;
        InventorySaveSystem.Save(_saveId, Inventory);
    }

    /// <summary>Ghi mọi inventory có Save Id đang tồn tại trong scene hiện tại.</summary>
    public static void SaveAll()
    {
        for (int i = 0; i < _persistentOwners.Count; i++)
            if (_persistentOwners[i] != null) _persistentOwners[i].SaveNow();
    }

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

    [ContextMenu("Delete Save File")]
    private void DeleteSave() => InventorySaveSystem.Delete(_saveId);
}