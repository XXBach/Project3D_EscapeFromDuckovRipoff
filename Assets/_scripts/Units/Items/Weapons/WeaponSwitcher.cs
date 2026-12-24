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

    private WeaponSwitcherState _currentWeaponSwitchState;
    // Start is called once before the first execution of Update after the MonoBehaviour is created

    [Header("IK Left Hand")]
    [SerializeField] private Rig _handRig;
    [SerializeField] private Transform _leftHandTarget; // con của RightHand
    [SerializeField] private Transform _firstGrip;      // con của súng 1
    [SerializeField] private Transform _secondGrip;     // con của súng 2

    private void Awake()
    {
        _firstGun.SetActive(false);
        _secondGun.SetActive(false);
        _meleeWeapon.SetActive(false);
        _handRig.weight = 0;
    }
    private void OnEnable() => Bus<ItemEquipped>.OnEvent += HandleEquipped;
    private void OnDisable() => Bus<ItemEquipped>.OnEvent -= HandleEquipped;
    private void Start() => Refresh();
    private void HandleEquipped(ItemEquipped _) => Refresh();
    // Update is called once per frame
    private void Update()
    {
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

        Transform grip = state == WeaponSwitcherState.PrimaryWeapon ? _firstGrip
                       : state == WeaponSwitcherState.SecondaryWeapon ? _secondGrip
                       : null;
        if (grip != null) _leftHandTarget.SetPositionAndRotation(grip.position, grip.rotation);
        _handRig.weight = grip != null ? 1f : 0f;

        PlayerGunBehavior gun = state == WeaponSwitcherState.PrimaryWeapon ? _firstGun.GetComponent<PlayerGunBehavior>()
                              : state == WeaponSwitcherState.SecondaryWeapon ? _secondGun.GetComponent<PlayerGunBehavior>()
                              : null;
        Bus<WeaponSwitch>.Raise(new WeaponSwitch(gun, state == WeaponSwitcherState.MeleeWeapon));
    }
}
