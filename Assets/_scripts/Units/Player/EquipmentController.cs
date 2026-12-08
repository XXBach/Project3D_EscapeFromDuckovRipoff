using UnityEngine;

/// <summary>
/// Nối inventory trang bị với vũ khí của Player: ô 0 = súng chính, ô 1 = súng phụ, ô 2 = cận chiến.
/// Gắn lên Player (PlayerCapsule). Ô trống = không có vũ khí ở vị trí đó (không bắn/đánh được).
/// </summary>
public class EquipmentController : MonoBehaviour
{
    [Tooltip("InventoryOwner có tích Is Player Equipment")]
    [SerializeField] private InventoryOwner _equipmentOwner;
    [SerializeField] private PlayerGunBehavior _primaryGun;
    [SerializeField] private PlayerGunBehavior _secondaryGun;
    [SerializeField] private PlayerMeleeBehavior _meleeWeapon;

    private readonly ItemIdentifier[] _applied = new ItemIdentifier[3];

    private void OnEnable() => Bus<InventoryChanged>.OnEvent += HandleInventoryChanged;
    private void OnDisable() => Bus<InventoryChanged>.OnEvent -= HandleInventoryChanged;

    // Start (không phải Awake) để InventoryOwner kịp tạo/tải inventory
    private void Start()
    {
        if (_equipmentOwner == null || _equipmentOwner.Inventory == null)
        {
            Debug.LogWarning("EquipmentController: chưa gán Equipment Owner", this);
            return;
        }
        for (int i = 0; i < 3; i++) Apply(i, true);
    }

    private void HandleInventoryChanged(InventoryChanged e)
    {
        if (_equipmentOwner == null || e._inventory != _equipmentOwner.Inventory) return;
        Apply(e._slotIndex, false);
    }

    private void Apply(int slot, bool force)
    {
        if (slot < 0 || slot > 2) return;

        ItemInstance item = _equipmentOwner.Inventory.GetItemAt(slot);
        ItemIdentifier def = item != null ? item.Definition : null;

        // Chỉ lắp lại khi vũ khí thật sự đổi (tránh reset đạn mỗi lần có event không liên quan)
        if (!force && _applied[slot] == def) return;
        _applied[slot] = def;

        switch (slot)
        {
            case 0: if (_primaryGun != null) _primaryGun.SetWeapon(def as FireArmsBaseStats); break;
            case 1: if (_secondaryGun != null) _secondaryGun.SetWeapon(def as FireArmsBaseStats); break;
            case 2: if (_meleeWeapon != null) _meleeWeapon.SetWeapon(def as MeleeBaseStats); break;
        }
    }
}
