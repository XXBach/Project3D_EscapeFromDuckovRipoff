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
        // Cảnh báo ngay trong Editor nếu kéo nhầm script không implement interface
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
    }

    private void OnDisable()
    {
        Bus<BulletAmmountChange>.OnEvent -= HandleAmmoChange;
        Bus<WeaponSwitch>.OnEvent -= HandleWeaponSwitch;
    }

    private void HandleAmmoChange(BulletAmmountChange args)
    {
        // Chỉ cập nhật khi đúng súng đang hiển thị (súng ẩn không raise, nhưng kiểm tra cho chắc)
        if (args._source != _bulletQuantitySource) return;
        Refresh();
    }

    private void HandleWeaponSwitch(WeaponSwitch args)
    {
        // Đổi sang melee thì _switchToWeapon = null
        _bulletQuantitySource = args._switchToWeapon;
        Refresh();
    }

    private void Refresh()
    {
        _bulletText.text = _bulletQuantitySource != null
            ? _bulletQuantitySource.GetCurrentBulletAmount().ToString()
            : string.Empty;
    }
}