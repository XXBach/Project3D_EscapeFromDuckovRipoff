using System.Collections;
using UnityEngine;

/// <summary>
/// Vũ khí cận chiến của Enemy. Dùng lại MeleeWeapon + MeleeBaseStats giống PlayerMeleeBehavior:
///  - Damage / Crit lấy từ EffectiveStats
///  - Cooldown = 1 / AttackSpeed
/// Khác Player: không dùng Bus&lt;MeleeHit&gt; (vì PlayerMeleeBehavior cũng nghe event này và sẽ tính nhầm sát thương
/// bằng vũ khí của Player). Enemy kiểm tra trực tiếp mục tiêu mà EnemyBehavior truyền vào.
/// </summary>
public class EnemyMeleeBehavior : MonoBehaviour, IEnemyWeapon
{
    [Header("Weapon")]
    [SerializeField] private MeleeWeapon _usingMeleeWeapon;

    [Header("Hit Detection")]
    [Tooltip("Tầm đánh (m), tính từ tâm Enemy tới tâm mục tiêu")]
    [SerializeField] private float _attackRange = 2f;
    [Tooltip("Nửa góc trước mặt mà đòn đánh có thể trúng (độ)")]
    [SerializeField] private float _hitHalfAngle = 60f;
    [SerializeField] private float _damageMultiplier = 1f;

    [Header("Swing Visual (không bắt buộc)")]
    [SerializeField] private Transform _pivotTransform;
    [SerializeField] private float _minSwingY = -30f;
    [SerializeField] private float _maxSwingY = 30f;
    [SerializeField] private float _swingSpeed = 300f;
    [Tooltip("Đòn đánh gây sát thương khi cú vung đi được bao nhiêu % (0 - 1)")]
    [Range(0f, 1f)] [SerializeField] private float _hitMoment = 0.5f;

    [Header("Audio")]
    [SerializeField] private AudioClip _swingSound;
    [SerializeField] private AudioSource _weaponAudioSource;

    private CharacterDataManager _owner;
    private Quaternion _originalRotation = Quaternion.identity;
    private Coroutine _swingCoroutine;
    private float _cooldownTime;
    private float _nearestAvailableHitTime;
    private bool _isSwinging;
    private bool _isReady;

    public bool CanAttack => _isReady && !_isSwinging && Time.time >= _nearestAvailableHitTime;

    public float GetAttackRange() => _attackRange;

    private void Awake()
    {
        _owner = GetComponentInParent<CharacterDataManager>();

        if (_usingMeleeWeapon == null || _usingMeleeWeapon.BaseStats == null)
        {
            Debug.LogError("EnemyMeleeBehavior: chưa gán MeleeBaseStats cho _usingMeleeWeapon", this);
            return;
        }

        _usingMeleeWeapon.WeaponBasicSetup();
        _cooldownTime = CalculateCooldownTime(_usingMeleeWeapon.EffectiveStats.CurrentAttackSpeed);
        if (_weaponAudioSource == null) _weaponAudioSource = GetComponent<AudioSource>();
        if (_pivotTransform != null) _originalRotation = _pivotTransform.localRotation;
        _isReady = true;
    }

    public void Attack(CharacterDataManager target, Vector3 aimPoint)
    {
        if (!CanAttack || target == null) return;

        _nearestAvailableHitTime = Time.time + _cooldownTime;
        _swingCoroutine = StartCoroutine(SwingCoroutine(target));
    }

    public void Cancel()
    {
        if (_swingCoroutine != null) StopCoroutine(_swingCoroutine);
        _swingCoroutine = null;
        _isSwinging = false;
        if (_pivotTransform != null) _pivotTransform.localRotation = _originalRotation;
    }

    private void OnDisable()
    {
        Cancel();
    }

    // Giống AttackCoroutine của PlayerMeleeBehavior: xoay pivot từ min -> max.
    // Điểm khác: tới "_hitMoment" thì kiểm tra trúng mục tiêu 1 lần.
    private IEnumerator SwingCoroutine(CharacterDataManager target)
    {
        _isSwinging = true;
        if (_weaponAudioSource != null && _swingSound != null) _weaponAudioSource.PlayOneShot(_swingSound);

        bool hitDone = false;
        float speed = Mathf.Max(1f, _swingSpeed);
        float angle = _minSwingY;

        while (!Mathf.Approximately(angle, _maxSwingY))
        {
            angle = Mathf.MoveTowards(angle, _maxSwingY, speed * Time.deltaTime);
            if (_pivotTransform != null) _pivotTransform.localRotation = Quaternion.Euler(0f, angle, 0f);

            if (!hitDone && Mathf.InverseLerp(_minSwingY, _maxSwingY, angle) >= _hitMoment)
            {
                hitDone = true;
                TryHit(target);
            }
            yield return null;
        }

        if (!hitDone) TryHit(target);   // phòng trường hợp min == max

        if (_pivotTransform != null) _pivotTransform.localRotation = _originalRotation;
        _isSwinging = false;
        _swingCoroutine = null;
    }

    private void TryHit(CharacterDataManager target)
    {
        if (target == null) return;
        if (_owner != null && target.GetDomain() == _owner.GetDomain()) return;   // không đánh phe mình

        Transform ownerTransform = _owner != null ? _owner.transform : transform;
        Vector3 toTarget = target.transform.position - ownerTransform.position;
        toTarget.y = 0f;

        if (toTarget.magnitude > _attackRange * 1.25f) return;                       // đã chạy ra ngoài tầm
        if (Vector3.Angle(ownerTransform.forward, toTarget) > _hitHalfAngle) return; // không còn ở trước mặt

        MeleeWeaponCurrentStats s = _usingMeleeWeapon.EffectiveStats;
        bool isCrit = Random.value * 100f < s.CurrentCritChance;

        float damage = s.CurrentDamage * _damageMultiplier;
        if (isCrit) damage *= Mathf.Max(1f, s.CurrentCritDamageMultiplier);

        DamageCalculator.GetArmorPen(Mathf.RoundToInt(s.CurrentArmorPenetrationLevel), out float penPercent, out float penFlat);

        target.TakeHit(new HitInfo
        {
            Damage = damage,
            ArmorPenPercent = penPercent,
            ArmorPenFlat = penFlat,
            BleedChance = Mathf.Clamp01(s.CurrentChanceToBleed / 100f),
            IsHeadshot = false,
            IsCrit = isCrit,
            Zone = HitZoneType.Body,
            SourceDomain = _owner != null ? _owner.GetDomain() : Domain.Enemy,
            Point = target.transform.position,
            Direction = toTarget.normalized
        });
    }

    public float CalculateCooldownTime(float attackSpeed, float modifier = 0)
    {
        _cooldownTime = 1f / Mathf.Max(0.01f, attackSpeed + modifier);
        return _cooldownTime;
    }
}
