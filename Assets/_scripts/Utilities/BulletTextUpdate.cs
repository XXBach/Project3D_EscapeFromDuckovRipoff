using UnityEngine;
using TMPro;

public class BulletTextUpdate : MonoBehaviour
{
    [Tooltip("Kéo PlayerGunBehavior (hoặc bất kỳ script implement IBulletQuantitySource) vào đây")]
    [SerializeField] private MonoBehaviour _bulletSourceBehaviour;
    [SerializeField] private TMP_Text _bulletText;

    private IBulletQuantitySource _bulletQuantitySource;

    private void Awake()
    {
        if (_bulletText == null) _bulletText = GetComponent<TMP_Text>();
        _bulletQuantitySource = _bulletSourceBehaviour as IBulletQuantitySource;
        Refresh();
    }

    private void OnValidate()
    {
        if (_bulletSourceBehaviour != null && !(_bulletSourceBehaviour is IBulletQuantitySource))
        {
            Debug.LogWarning($"{_bulletSourceBehaviour.name} không implement IBulletQuantitySource", this);
            _bulletSourceBehaviour = null;
        }
    }

    private void OnEnable()
    {
        Bus<BulletAmmountChange>.OnEvent += HandleAmmoChange;
        Bus<WeaponSwitch>.OnEvent += HandleWeaponSwitch;
        Bus<InventoryChanged>.OnEvent += HandleInventoryChanged;     // đạn dự trữ trong balo đổi
    }

    private void OnDisable()
    {
        Bus<BulletAmmountChange>.OnEvent -= HandleAmmoChange;
        Bus<WeaponSwitch>.OnEvent -= HandleWeaponSwitch;
        Bus<InventoryChanged>.OnEvent -= HandleInventoryChanged;
    }

    private void HandleAmmoChange(BulletAmmountChange args)
    {
        if (args._source != _bulletQuantitySource) return;
        Refresh();
    }

    private void HandleWeaponSwitch(WeaponSwitch args)
    {
        _bulletQuantitySource = args._switchToWeapon;   // đổi sang melee thì null
        Refresh();
    }

    private void HandleInventoryChanged(InventoryChanged args)
    {
        if (_bulletQuantitySource != null) Refresh();
    }

    private void Refresh()
    {
        if (_bulletQuantitySource == null) { _bulletText.text = string.Empty; return; }
        int magazine = _bulletQuantitySource.GetCurrentBulletAmount();
        int reserve = _bulletQuantitySource.GetReserveBulletAmount();
        _bulletText.text = reserve < 0 ? $"{magazine} / INF" : $"{magazine} / {reserve}";
    }
}