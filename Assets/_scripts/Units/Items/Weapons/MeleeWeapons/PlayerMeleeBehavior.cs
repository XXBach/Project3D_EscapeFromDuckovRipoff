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

    [Header("Configuration")]
    [SerializeField] private float _maxSwingY;
    [SerializeField] private float _minSwingY;
    [SerializeField] private float _swingSpeed;

    private float _cooldownTime;
    private float _lastHitTime;
    private float _nearestAvailableHitTime;
    private Quaternion _originalRotation;
    private Coroutine _swingCoroutine;
    private bool _hasWeapon;
    public bool HasWeapon => _hasWeapon;

    public void Awake()
    {
        _hasWeapon = _usingMeleeWeapon.BaseStats != null;
        if (_hasWeapon)
        {
            _usingMeleeWeapon.WeaponBasicSetup();
            _cooldownTime = CalculateCooldownTime(_usingMeleeWeapon.EffectiveStats.CurrentAttackSpeed);
        }
        if (_weaponAudioSource == null) _weaponAudioSource = GetComponent<AudioSource>();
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
        if (_swingCoroutine != null) StopCoroutine(_swingCoroutine);
        _swingCoroutine = null;
        if (_damageDealer != null) _damageDealer.EndSwing();
    }

    /// <summary>Đổi vũ khí cận chiến từ ô trang bị. null = tay không (không đánh được).</summary>
    public void SetWeapon(MeleeBaseStats stats)
    {
        if (_swingCoroutine != null)
        {
            StopCoroutine(_swingCoroutine);
            _swingCoroutine = null;
            if (_damageDealer != null) _damageDealer.EndSwing();
        }
        _usingMeleeWeapon.SetBaseStats(stats);
        _hasWeapon = stats != null;
        if (_hasWeapon)
        {
            _usingMeleeWeapon.WeaponBasicSetup();
            CalculateCooldownTime(_usingMeleeWeapon.EffectiveStats.CurrentAttackSpeed);
        }
    }

    public void HandleAttack(AttackTriggered attackEvent)
    {
        if (!_hasWeapon || Time.time < _nearestAvailableHitTime) return;
        _nearestAvailableHitTime = Time.time + _cooldownTime;
        _lastHitTime = Time.time;
        NoiseEmitted.Emit(transform.position, _usingMeleeWeapon.BaseStats.SoundRange, Domain.Player);
        if (_swingCoroutine != null)
        {
            StopCoroutine(_swingCoroutine);
            _damageDealer.EndSwing();
        }
        _pivotTransform.localRotation = _originalRotation;
        _swingCoroutine = StartCoroutine(AttackCoroutine());
    }
    public IEnumerator AttackCoroutine()
    {
        if (_weaponAudioSource != null && _swingSound != null) _weaponAudioSource.PlayOneShot(_swingSound);
        _damageDealer.BeginSwing();
        float swingingAngle = _minSwingY;
        _pivotTransform.localRotation = Quaternion.Euler(new Vector3(0, swingingAngle, 0));
        while (!(Mathf.Approximately(swingingAngle, _maxSwingY)))
        {
            swingingAngle = Mathf.MoveTowards(swingingAngle, _maxSwingY, _swingSpeed * Time.deltaTime);
            _pivotTransform.localRotation = Quaternion.Euler(0f, swingingAngle, 0f);
            yield return null;
        }
        _damageDealer.EndSwing();
        _pivotTransform.localRotation = _originalRotation;
        _swingCoroutine = null;
    }
    public float CalculateCooldownTime(float attackSpeed, float modifier = 0)
    {
        _cooldownTime = 1f / Mathf.Max(0.01f, attackSpeed + modifier);
        return _cooldownTime;
    }
    public float CalculateHitDamage(float modifier = 0)
    {
        return _usingMeleeWeapon.EffectiveStats.CurrentDamage + modifier;
    }
    public void HandleDamageDeal(MeleeHit hitArgs)
    {
        if (!_hasWeapon || hitArgs._target == null) return;

        var s = _usingMeleeWeapon.EffectiveStats;
        bool isCrit = CheatFlags.AlwaysMeleeCrit || Random.value * 100f < s.CurrentCritChance;

        float damage = CalculateHitDamage(0);
        if (isCrit) damage *= Mathf.Max(1f, s.CurrentCritDamageMultiplier);
        if (CheatFlags.OneHitKill) damage = CheatFlags.OneHitKillDamage;

        DamageCalculator.GetArmorPen(Mathf.RoundToInt(s.CurrentArmorPenetrationLevel), out float penPercent, out float penFlat);
        hitArgs._target.TakeHit(new HitInfo
        {
            Damage = damage,
            ArmorPenPercent = penPercent,
            ArmorPenFlat = penFlat,
            BleedChance = Mathf.Clamp01(s.CurrentChanceToBleed / 100f),   // MeleeBaseStats dùng thang 0..100
            IsHeadshot = false,
            IsCrit = isCrit,
            Zone = HitZoneType.Body,
            SourceDomain = Domain.Player,
            Point = hitArgs._target.transform.position,
            Direction = transform.forward
        });
    }
}
