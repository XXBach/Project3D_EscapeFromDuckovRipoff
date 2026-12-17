using System.Collections;
using UnityEngine;

/// <summary>
/// Vũ khí súng của Enemy. Dùng lại RangedWeapon + FireArmsBaseStats + Ammo giống PlayerGunBehavior:
///  - Damage = CurrentDamage * DamageCoefficient của đạn
///  - Cooldown = 1 / FireRate, băng đạn = MagazineCapacity, reload = ReloadTime
///  - Độ lệch (spread) = min(HipFireSpread, MaxSpread), cùng công thức với Player
/// Đạn được bắn qua BulletManager.Spawn với Domain của Enemy.
/// Không dùng CheatFlags, vì cheat chỉ dành cho Player.
/// </summary>
public class EnemyGunBehavior : MonoBehaviour, IEnemyWeapon
{
    [Header("Prefabs")]
    [SerializeField] private Ammo _usingBullet;
    [SerializeField] private RangedWeapon _usingGun;

    [Tooltip("Bullet Spawn Point")]
    [SerializeField] private Transform _bulletSpawnPoint;

    [Header("Audio")]
    [SerializeField] private AudioClip _reloadSound;
    [SerializeField] private AudioClip _shootingSound;
    [SerializeField] private AudioSource _weaponAudioSource;

    [Header("Accuracy & Damage")]
    [Tooltip("1 = lệch giống Player khi bắn hông. Tăng lên để enemy bắn dở hơn, giảm xuống để chuẩn hơn")]
    [SerializeField] private float _spreadMultiplier = 1f;
    [SerializeField] private float _verticalFactor = 0.5f;
    [SerializeField] private float _damageMultiplier = 1f;

    private CharacterDataManager _owner;
    private int _currentAmmoAmount;
    private float _cooldownTime;
    private float _nearestAvailableShootingTime;
    private bool _isReloading;
    private bool _isReady;
    private bool _isBursting;
    private Coroutine _burstRoutine;

    public bool CanAttack => _isReady && !_isReloading && !_isBursting && Time.time >= _nearestAvailableShootingTime;

    public float GetAttackRange() => _usingGun.GetAttackRange();   // CurrentRange của súng

    private void Awake()
    {
        _owner = GetComponentInParent<CharacterDataManager>();

        if (_usingGun == null || _usingGun.BaseStats == null || _usingBullet == null || _usingBullet.BaseStats == null)
        {
            Debug.LogError("EnemyGunBehavior: chưa gán FireArmsBaseStats cho _usingGun hoặc AmmoBaseStats cho _usingBullet", this);
            return;
        }

        _usingGun.WeaponBasicSetup();
        _cooldownTime = CalculateCooldownTime(_usingGun.EffectiveStats.CurrentFireRate);
        if (_weaponAudioSource == null) _weaponAudioSource = GetComponent<AudioSource>();
        _currentAmmoAmount = _usingGun.EffectiveStats.CurrentMagazineCapacity;
        _isReloading = false;
        _isReady = true;
    }

    private void OnDisable()
    {
        _isReloading = false;   // coroutine tự dừng khi object bị tắt
        _isBursting = false;
        _burstRoutine = null;
    }

    public void Attack(CharacterDataManager target, Vector3 aimPoint)
    {
        if (!CanAttack) return;

        if (_currentAmmoAmount <= 0)
        {
            StartReload();
            return;
        }
        if (BulletManager.Instance == null)
        {
            Debug.LogError("EnemyGunBehavior: không có BulletManager trong scene", this);
            return;
        }

        _nearestAvailableShootingTime = Time.time + _cooldownTime;

        // Auto và Manual giống nhau với enemy: AI chỉ bắn tối đa 1 viên mỗi cooldown. Chỉ Burst khác.
        if (_usingGun.BaseStats.FireMode == FireMode.Burst) _burstRoutine = StartCoroutine(BurstCoroutine(target, aimPoint));
        else FireOneShot(aimPoint);
    }

    private void FireOneShot(Vector3 aimPoint)
    {
        Vector3 origin = _bulletSpawnPoint != null ? _bulletSpawnPoint.position : transform.position;
        Vector3 direction = GetShotDirection(origin, aimPoint);
        Domain ownerDomain = _owner != null ? _owner.GetDomain() : Domain.Enemy;

        BulletManager.Instance.Spawn(
            origin,
            direction,
            _usingBullet.BaseStats.Speed * _usingGun.BaseStats.BulletSpeed,
            _usingGun.EffectiveStats.CurrentRange,
            CalculateShootingDamage(),
            _usingBullet.BaseStats,
            ownerDomain,
            _usingGun.EffectiveStats.CurrentCritDamageMultiplier,
            _usingGun.EffectiveStats.CurrentChanceToBleed);
        NoiseEmitted.Emit(transform.position, _usingGun.BaseStats.SoundRange, Domain.Enemy);
        _currentAmmoAmount--;
        if (_weaponAudioSource != null && _shootingSound != null) _weaponAudioSource.PlayOneShot(_shootingSound);

        if (_currentAmmoAmount <= 0) StartReload();   // hết đạn thì tự reload
    }

    private IEnumerator BurstCoroutine(CharacterDataManager target, Vector3 aimPoint)
    {
        _isBursting = true;
        Vector3 aimOffset = target != null ? aimPoint - target.transform.position : Vector3.zero;
        int count = Mathf.Max(1, _usingGun.BaseStats.BurstCount);
        float interval = Mathf.Max(0.01f, _usingGun.BaseStats.BurstInterval);
        for (int i = 0; i < count; i++)
        {
            if (_isReloading || _currentAmmoAmount <= 0) break;
            Vector3 point = target != null ? target.transform.position + aimOffset : aimPoint;   // bám theo mục tiêu đang di chuyển
            FireOneShot(point);
            if (i < count - 1) yield return new WaitForSeconds(interval);
        }
        _nearestAvailableShootingTime = Time.time + _cooldownTime;
        _isBursting = false;
        _burstRoutine = null;
    }

    public void Cancel()
    {
        if (_burstRoutine != null) StopCoroutine(_burstRoutine);
        _burstRoutine = null;
        _isBursting = false;
    }

    private void StartReload()
    {
        if (_isReloading) return;
        StartCoroutine(ReloadCoroutine());
    }

    private IEnumerator ReloadCoroutine()
    {
        _isReloading = true;
        if (_weaponAudioSource != null && _reloadSound != null) _weaponAudioSource.PlayOneShot(_reloadSound);

        yield return new WaitForSeconds(_usingGun.EffectiveStats.CurrentReloadTime);

        _currentAmmoAmount = _usingGun.EffectiveStats.CurrentMagazineCapacity;
        _isReloading = false;
    }

    // Hướng đạn = hướng từ nòng tới điểm ngắm + lệch ngẫu nhiên trong nón spread (giống GetShotDirection của Player).
    private Vector3 GetShotDirection(Vector3 origin, Vector3 aimPoint)
    {
        Vector3 baseDir = aimPoint - origin;
        if (baseDir.sqrMagnitude < 0.0001f) baseDir = transform.forward;
        baseDir.Normalize();

        float spread = Mathf.Min(_usingGun.EffectiveStats.CurrentHipFireSpread, _usingGun.BaseStats.MaxSpread) * _spreadMultiplier;
        float half = spread * 0.5f;   // spread là góc nón đầy đủ (độ)
        float yaw = Random.Range(-half, half);
        float pitch = Random.Range(-half, half) * _verticalFactor;

        return Quaternion.LookRotation(baseDir) * Quaternion.Euler(-pitch, yaw, 0f) * Vector3.forward;
    }

    public float CalculateCooldownTime(float fireRate, float modifier = 0)
    {
        _cooldownTime = 1f / Mathf.Max(0.01f, fireRate + modifier);
        return _cooldownTime;
    }

    public float CalculateShootingDamage(float modifier = 0)
    {
        return _usingGun.EffectiveStats.CurrentDamage * _usingBullet.BaseStats.DamageCoefficient * _damageMultiplier + modifier;
    }
}