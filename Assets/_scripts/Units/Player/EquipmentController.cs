using UnityEngine;

/// <summary>
/// Nối inventory trang bị với vũ khí của Player: ô 0 = súng chính, ô 1 = súng phụ, ô 2 = cận chiến.
/// Gắn lên Player (PlayerCapsule). Ô trống = không có vũ khí ở vị trí đó (không bắn/đánh được).
/// </summary>
public class EquipmentController : MonoBehaviour
{
    private const int HeadArmorSlot = 3;
    private const int BodyArmorSlot = 4;
    private const int SlotCount = 5;
    [Tooltip("InventoryOwner có tích Is Player Equipment")]
    [SerializeField] private InventoryOwner _equipmentOwner;
    [SerializeField] private PlayerGunBehavior _primaryGun;
    [SerializeField] private PlayerGunBehavior _secondaryGun;
    [SerializeField] private PlayerMeleeBehavior _meleeWeapon;
    [Tooltip("Để trống sẽ tự lấy CharacterArmor trên cùng object")]
    [SerializeField] private CharacterArmor _armor;
    private readonly ItemIdentifier[] _applied = new ItemIdentifier[SlotCount];

    private void OnEnable() => Bus<InventoryChanged>.OnEvent += HandleInventoryChanged;
    private void OnDisable() => Bus<InventoryChanged>.OnEvent -= HandleInventoryChanged;

    // Start (không phải Awake) để InventoryOwner kịp tạo/tải inventory
    private void Start()
    {
        if (_armor == null) _armor = GetComponent<CharacterArmor>();
        if (_equipmentOwner == null || _equipmentOwner.Inventory == null)
        {
            Debug.LogWarning("EquipmentController: chưa gán Equipment Owner", this);
            return;
        }
        for (int i = 0; i < SlotCount; i++) Apply(i, true);
    }

    private void HandleInventoryChanged(InventoryChanged e)
    {
        if (_equipmentOwner == null || e._inventory != _equipmentOwner.Inventory) return;
        Apply(e._slotIndex, false);
    }

    private void Apply(int slot, bool force)
    {
        if (slot < 0 || slot >= SlotCount) return;

        ItemInstance item = _equipmentOwner.Inventory.GetItemAt(slot);
        ItemIdentifier def = item != null ? item.Definition : null;

        // Chỉ lắp lại khi món đồ thật sự đổi (tránh reset đạn mỗi lần có event không liên quan)
        if (!force && _applied[slot] == def) return;
        _applied[slot] = def;

        switch (slot)
        {
            case 0: if (_primaryGun != null) _primaryGun.SetWeapon(def as FireArmsBaseStats); break;
            case 1: if (_secondaryGun != null) _secondaryGun.SetWeapon(def as FireArmsBaseStats); break;
            case 2: if (_meleeWeapon != null) _meleeWeapon.SetWeapon(def as MeleeBaseStats); break;
            case HeadArmorSlot: ApplyArmor(HitZoneType.Head, def); break;
            case BodyArmorSlot: ApplyArmor(HitZoneType.Body, def); break;
        }
        Bus<ItemEquipped>.Raise(new ItemEquipped(def));
    }
    /// <summary>Trả đạn trong băng của cả 2 súng về balo (gọi ngay trước khi lưu).</summary>
    public void ReturnMagazinesToBackpack()
    {
        if (_primaryGun != null) _primaryGun.ReturnMagazineToBackpack();
        if (_secondaryGun != null) _secondaryGun.ReturnMagazineToBackpack();
    }
    private void ApplyArmor(HitZoneType zone, ItemIdentifier def)
    {
        if (_armor == null) return;
        var armor = def as ArmorStats;
        _armor.SetEquippedArmor(zone, armor != null ? armor.ArmorValue : 0f);   // ô trống = 0
    }
}
