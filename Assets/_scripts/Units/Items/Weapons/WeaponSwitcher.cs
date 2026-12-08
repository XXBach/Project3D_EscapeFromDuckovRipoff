using StarterAssets;
using UnityEngine;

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

    private WeaponSwitcherState _currentWeaponSwitcherState;
    private WeaponSwitcherState _previousWeaponSwitcherState;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private void Awake()
    {
        _firstGun.SetActive(true);
        _secondGun.SetActive(false);
        _meleeWeapon.SetActive(false);
        _currentWeaponSwitcherState = WeaponSwitcherState.PrimaryWeapon;
        _previousWeaponSwitcherState = WeaponSwitcherState.PrimaryWeapon;
    }

    // Update is called once per frame
    void Update()
    {
        WeaponSwitch();
    }
    public void WeaponSwitch()
    {
        SetCurrentWeaponSwitcherState();
        if (_currentWeaponSwitcherState == _previousWeaponSwitcherState) return;
        if (InventoryPanelManager.IsInventoryOpen) { 
            _input.weaponSwitch = 0; 
            return; 
        }
        if (_input.weaponSwitch > 0)
        {
            switch (_currentWeaponSwitcherState)
            {
                case WeaponSwitcherState.PrimaryWeapon:
                    {
                        _firstGun.SetActive(true);
                        _secondGun.SetActive(false);
                        _meleeWeapon.SetActive(false);
                        _previousWeaponSwitcherState = WeaponSwitcherState.PrimaryWeapon;
                        _input.weaponSwitch = 0;
                        Bus<WeaponSwitch>.Raise(new WeaponSwitch(_firstGun.GetComponent<PlayerGunBehavior>()));
                        return;
                    }
                case WeaponSwitcherState.SecondaryWeapon:
                    {
                        _firstGun.SetActive(false);
                        _secondGun.SetActive(true);
                        _meleeWeapon.SetActive(false);
                        _previousWeaponSwitcherState = WeaponSwitcherState.SecondaryWeapon;
                        Bus<WeaponSwitch>.Raise(new WeaponSwitch(_secondGun.GetComponent<PlayerGunBehavior>()));
                        _input.weaponSwitch = 0;
                        return;
                    }
                case WeaponSwitcherState.MeleeWeapon:
                    {
                        _firstGun.SetActive(false);
                        _secondGun.SetActive(false);
                        _meleeWeapon.SetActive(true);
                        _previousWeaponSwitcherState = WeaponSwitcherState.MeleeWeapon;
                        Bus<WeaponSwitch>.Raise();
                        _input.weaponSwitch = 0;
                        return;
                    }
                default:
                    {
                        _firstGun.SetActive(false);
                        _secondGun.SetActive(false);
                        _meleeWeapon.SetActive(false);
                        _previousWeaponSwitcherState = WeaponSwitcherState.None;
                        Bus<WeaponSwitch>.Raise();
                        _input.weaponSwitch = 0;
                        return;
                    }
            }
        }
    }
    public void SetCurrentWeaponSwitcherState()
    {
        switch (_input.weaponSwitch)
        {
            case 1:
                {
                    _currentWeaponSwitcherState = WeaponSwitcherState.PrimaryWeapon;
                    return;
                }
            case 2:
                {
                    _currentWeaponSwitcherState = WeaponSwitcherState.SecondaryWeapon;
                    return;
                }
            case 3:
                {
                    _currentWeaponSwitcherState = WeaponSwitcherState.MeleeWeapon;
                    return;
                }
            default:
                {
                    return;
                }
        }
    }
}
