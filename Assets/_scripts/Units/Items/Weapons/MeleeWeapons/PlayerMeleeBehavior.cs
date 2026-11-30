using System.Collections;
using UnityEngine;

public class PlayerMeleeBehavior : MonoBehaviour
{
    [Header("Prefabs")]
    [SerializeField] private MeleeWeapon _usingMeleeWeapon;
    [SerializeField] private Transform _pivotTransform;
    [SerializeField] private MeleeDamageDealer _damageDealer;

    [Header("Audio")]
    [SerializeField] private AudioClip _swingSound;
    [SerializeField] private AudioSource _weaponAudioSource;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    
    [Header("Configuration")]
    [SerializeField] private float _maxSwingY;
    [SerializeField] private float _minSwingY;
    [SerializeField] private float _swingSpeed;

    
    private float _cooldownTime;
    private float _lastHitTime;
    private float _nearestAvailableHitTime;
    private Quaternion _originalRotation;
    private Coroutine _swingCoroutine;

    public void Awake()
    {
        _usingMeleeWeapon.WeaponBasicSetup();
        _cooldownTime = CalculateCooldownTime(_usingMeleeWeapon.EffectiveStats.CurrentAttackSpeed);
        _weaponAudioSource ??= GetComponent<AudioSource>();
        _lastHitTime = 0f;
        _nearestAvailableHitTime = 0f;
        _originalRotation = _pivotTransform.localRotation;
    }
    private void OnEnable()
    {
        Bus<AttackTriggered>.OnEvent += HandleAttack;
        Bus<MeleeHit>.OnEvent += HandleDamageDeal;
    }
    private void OnDisable()
    {
        Bus<AttackTriggered>.OnEvent -= HandleAttack;
        Bus<MeleeHit>.OnEvent -= HandleDamageDeal;
    }
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    public void HandleAttack(AttackTriggered attackEvent)
    {
        if (Time.time < _nearestAvailableHitTime)
        {
            return;
        }
        _nearestAvailableHitTime = Time.time + _cooldownTime;
        _lastHitTime = Time.time;
        if (_swingCoroutine != null) StopCoroutine(nameof(AttackCoroutine));
        _swingCoroutine = StartCoroutine(nameof(AttackCoroutine));
        _pivotTransform.rotation = _originalRotation;
    }
    public IEnumerator AttackCoroutine()
    {
        _weaponAudioSource.PlayOneShot(_swingSound);
        _damageDealer.BeginSwing();
        float swingingAngle = _minSwingY;
        _pivotTransform.localRotation = Quaternion.Euler(new Vector3(0, swingingAngle, 0));
        while(!(Mathf.Approximately(swingingAngle, _maxSwingY)))
        {
            swingingAngle = Mathf.MoveTowards(swingingAngle, _maxSwingY, _swingSpeed * Time.deltaTime);
            _pivotTransform.localRotation = Quaternion.Euler(0f, swingingAngle, 0f);
            yield return null;
        }
        _damageDealer.EndSwing();
        _pivotTransform.localRotation = _originalRotation;   // trả về vị trí ban đầu khi vung xong
        _swingCoroutine = null;
    }
    public float CalculateCooldownTime(float attackSpeed, float modifier = 0)
    {
        _cooldownTime = 1f / (attackSpeed + modifier);
        return _cooldownTime;
    }
    public float CalculateHitDamage(float modifier = 0)
    {
        return _usingMeleeWeapon.EffectiveStats.CurrentDamage + modifier;
    }
    public void HandleDamageDeal(MeleeHit hitArgs)
    {
        if (hitArgs._target == null) return;

        var s = _usingMeleeWeapon.EffectiveStats;
        bool isCrit = CheatFlags.AlwaysMeleeCrit || Random.value * 100f < s.CurrentCritChance;

        float damage = CalculateHitDamage(0);
        if (isCrit) damage *= Mathf.Max(1f, s.CurrentCritDamageMultiplier);
        if (CheatFlags.OneHitKill) damage = CheatFlags.OneHitKillDamage;

        hitArgs._target.HealthChange(damage, true);
        Bus<DamageDealt>.Raise(new DamageDealt(hitArgs._target, damage, isCrit, false));
    }
}
