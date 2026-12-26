using UnityEngine;

public class MainCharAnimatorController : MonoBehaviour
{
    [SerializeField] private Animator _animatorController;
    [SerializeField] private CharacterDataManager _ownerDataManager;

    private static readonly int HitId = Animator.StringToHash("isHit");
    private static readonly int ReloadId = Animator.StringToHash("isReloading");
    private static readonly int AttackId = Animator.StringToHash("isAttacking");

    private void Awake()
    {
        if (_animatorController == null) _animatorController = GetComponent<Animator>();
        Bus<AttackTriggered>.OnEvent += HandleAttackAnimation;
        Bus<ReloadStarted>.OnEvent += HandleReloadAnimation;
        Bus<DamageDealt>.OnEvent += HandleHitAnimation;
        Bus<WeaponSwitch>.OnEvent += HandleSwitchingWeaponAnimation;
    }

    private void OnDestroy()
    {
        Bus<AttackTriggered>.OnEvent -= HandleAttackAnimation;
        Bus<ReloadStarted>.OnEvent -= HandleReloadAnimation;
        Bus<DamageDealt>.OnEvent -= HandleHitAnimation;
        Bus<WeaponSwitch>.OnEvent -= HandleSwitchingWeaponAnimation;
    }

    private void HandleAttackAnimation(AttackTriggered e) => _animatorController.SetTrigger(AttackId);

    private void HandleReloadAnimation(ReloadStarted e)
    {
        if (e._duration > 0f) _animatorController.SetTrigger(ReloadId);
        else _animatorController.ResetTrigger(ReloadId);
    }

    private void HandleHitAnimation(DamageDealt e)
    {
        if (e._target == _ownerDataManager) _animatorController.SetTrigger(HitId);
    }

    private void HandleSwitchingWeaponAnimation(WeaponSwitch e)
    {
        PlayerGunBehavior gun = e._switchToWeapon;
        SetWeight(1, gun != null && gun.HoldType == WeaponHoldType.Pistol);
        SetWeight(2, gun != null && gun.HoldType == WeaponHoldType.Rifle);
        SetWeight(3, e._isMelee);
    }

    private void SetWeight(int layer, bool active) =>
        _animatorController.SetLayerWeight(layer, active ? 1f : 0f);
}