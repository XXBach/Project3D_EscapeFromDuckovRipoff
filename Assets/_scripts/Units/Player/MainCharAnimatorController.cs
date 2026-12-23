using UnityEngine;

public class MainCharAnimatorController : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    [SerializeField] private Animator _animatorController;
    [SerializeField] private CharacterDataManager _ownerDataManager;
    private bool _hasAnimator;
    private int _animIDHitted;
    private int _animIDReloading;
    private int _animIDAttacking;
    private int _animIDAuto;
    private void AssignAnimationIDs()
    {
        _animIDHitted = Animator.StringToHash("isHit");
        _animIDReloading = Animator.StringToHash("isReloading");
        _animIDAttacking = Animator.StringToHash("isAttacking");
    }
    private void Awake()
    {
        if (_animatorController == null) _hasAnimator = TryGetComponent<Animator>(out _animatorController);
        else _hasAnimator = true;
        AssignAnimationIDs();
        Bus<AttackTriggered>.OnEvent += HandleAttackAnimation;
        Bus<ReloadStarted>.OnEvent += HandleReloadAnimation;
        Bus<DamageDealt>.OnEvent += HandleHitAnimation;
        Bus<WeaponSwitch>.OnEvent += HandleSwitchingWeaponAnimation;
        Bus<ItemEquipped>.OnEvent += HandleItemEquipped;
    }
    private void Start()
    {
        SetWeights(0, 0, 0);
    }
    // Update is called once per frame
    void Update()
    {
        
    }
    public void HandleAttackAnimation(AttackTriggered triggered)
    {
        _animatorController.SetTrigger(_animIDAttacking);
    }
    public void HandleReloadAnimation(ReloadStarted triggered)
    {
        _animatorController.SetTrigger(_animIDReloading);
    }
    public void HandleHitAnimation(DamageDealt triggered)
    {
        if(triggered._target == _ownerDataManager)
            _animatorController.SetTrigger(_animIDHitted);
    }
    public void HandleSwitchingWeaponAnimation(WeaponSwitch _switch)
    {
        switch (_switch._switchToWeapon.GetFireMode())
        {
            case FireMode.Manual:
                {
                    SetWeights(1, 0, 0);
                    break;
                }
            case FireMode.Auto:
                {
                    SetWeights(0, 1, 0);
                    break;
                }
            case FireMode.Burst:
                {
                    SetWeights(0, 0, 1);
                    break;
                }
            default:
                {
                    SetWeights(0, 0, 0);
                    break;
                }
        }
    }
    public void HandleItemEquipped(ItemEquipped equipped)
    {
        if (!equipped._switchToItem is FireArmsBaseStats)
        {
            Debug.Log($"Item: {equipped._switchToItem.ItemName} is not a FireArm");
            return;
        }
        else if(equipped._switchToItem == null)
        {
            Debug.Log($"No Item in this slot");
            return;
        }
        else
        {
            FireArmsBaseStats currentEquippedGun = equipped._switchToItem as FireArmsBaseStats;
            switch (currentEquippedGun.FireMode)
            {
                case FireMode.Manual:
                    {
                        SetWeights(1, 0, 0);
                        break;
                    }
                case FireMode.Auto:
                    {
                        SetWeights(0, 1, 0);
                        break;
                    }
                case FireMode.Burst:
                    {
                        SetWeights(0, 0, 1);
                        break;
                    }
                default:
                    {
                        SetWeights(0, 0, 0);
                        break;
                    }
            }
        }
        
    }
    private void SetWeights(float PistolLayerWeight, float RifleLayerWeight, float MeleeLayerWeight)
    {
        _animatorController.SetLayerWeight(1, PistolLayerWeight);
        _animatorController.SetLayerWeight(2, RifleLayerWeight);
        _animatorController.SetLayerWeight(3, MeleeLayerWeight);
    }
}
