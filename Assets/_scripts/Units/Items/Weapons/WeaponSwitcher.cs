using StarterAssets;
using UnityEngine;
using UnityEngine.Animations.Rigging;

public enum WeaponSwitcherState
{
    None = 0,
    PrimaryWeapon = 1,
    SecondaryWeapon = 2,
    MeleeWeapon = 3
}

public class WeaponSwitcher : MonoBehaviour
{
    [SerializeField] private GameObject _firstGun;
    [SerializeField] private GameObject _secondGun;
    [SerializeField] private GameObject _meleeWeapon;
    [SerializeField] private StarterAssetsInputs _input;

    [Header("IK Left Hand")]
    [SerializeField] private Rig _handRig;
    [SerializeField] private Transform _leftHandTarget; // con của RightHand
    [Tooltip("Tốc độ blend IK (weight/giây)")]
    [SerializeField] private float _ikBlendSpeed = 8f;

    private WeaponSwitcherState _currentWeaponSwitchState;
    private bool _hasGrip;
    private float _reloadEndTime;

    private float TargetRigWeight => _hasGrip && Time.time >= _reloadEndTime ? 1f : 0f;

    private void Awake()
    {
        _firstGun.SetActive(false);
        _secondGun.SetActive(false);
        _meleeWeapon.SetActive(false);
        _handRig.weight = 0f;
    }

    private void OnEnable()
    {
        Bus<ItemEquipped>.OnEvent += HandleEquipped;
        Bus<ReloadStarted>.OnEvent += HandleReload;
    }

    private void OnDisable()
    {
        Bus<ItemEquipped>.OnEvent -= HandleEquipped;
        Bus<ReloadStarted>.OnEvent -= HandleReload;
    }

    private void Start() => Refresh();
    private void HandleEquipped(ItemEquipped _) => Refresh();

    // duration <= 0 là hủy reload
    private void HandleReload(ReloadStarted e) =>
        _reloadEndTime = e._duration > 0f ? Time.time + e._duration : 0f;

    private void Update()
    {
        _handRig.weight = Mathf.MoveTowards(_handRig.weight, TargetRigWeight, _ikBlendSpeed * Time.deltaTime);

        int key = _input.weaponSwitch;
        if (key == 0) return;
        _input.weaponSwitch = 0;
        if (InventoryPanelManager.IsInventoryOpen) return;

        var next = (WeaponSwitcherState)key;
        if (next != _currentWeaponSwitchState && HasWeapon(next)) Show(next);
    }

    private bool HasWeapon(WeaponSwitcherState state) => state switch
    {
        WeaponSwitcherState.PrimaryWeapon => _firstGun.GetComponent<PlayerGunBehavior>().HasWeapon,
        WeaponSwitcherState.SecondaryWeapon => _secondGun.GetComponent<PlayerGunBehavior>().HasWeapon,
        WeaponSwitcherState.MeleeWeapon => _meleeWeapon.GetComponent<PlayerMeleeBehavior>().HasWeapon,
        _ => false
    };

    private void Refresh()
    {
        if (HasWeapon(_currentWeaponSwitchState)) { Show(_currentWeaponSwitchState); return; }

        for (int i = 1; i <= 3; i++)
            if (HasWeapon((WeaponSwitcherState)i)) { Show((WeaponSwitcherState)i); return; }

        Show(WeaponSwitcherState.None);
    }

    private void Show(WeaponSwitcherState state)
    {
        _currentWeaponSwitchState = state;
        _firstGun.SetActive(state == WeaponSwitcherState.PrimaryWeapon);
        _secondGun.SetActive(state == WeaponSwitcherState.SecondaryWeapon);
        _meleeWeapon.SetActive(state == WeaponSwitcherState.MeleeWeapon);

        PlayerGunBehavior gun = state == WeaponSwitcherState.PrimaryWeapon ? _firstGun.GetComponent<PlayerGunBehavior>()
                              : state == WeaponSwitcherState.SecondaryWeapon ? _secondGun.GetComponent<PlayerGunBehavior>()
                              : null;

        Transform grip = gun != null ? gun.LeftGrip : null;
        _hasGrip = grip != null;
        if (_hasGrip) _leftHandTarget.SetPositionAndRotation(grip.position, grip.rotation);
        _handRig.weight = TargetRigWeight;

        Bus<WeaponSwitch>.Raise(new WeaponSwitch(gun, state == WeaponSwitcherState.MeleeWeapon));
    }
}