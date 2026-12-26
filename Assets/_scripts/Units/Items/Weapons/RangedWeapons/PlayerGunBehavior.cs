using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;
public class PlayerGunBehavior : MonoBehaviour, IAimSource, ISpeedModifierSource, IBulletQuantitySource
{
    [Header("Prefabs")]
    [SerializeField] private Ammo _usingBullet;
    [SerializeField] private RangedWeapon _usingGun;
    [Tooltip("Bật: đạn lấy từ balo, reload trừ đạn dự trữ. Tắt: kiểu cũ (băng đạn nạp lại miễn phí)")]
    [SerializeField] private bool _useBackpackAmmo = true;

    [Tooltip("Bullet Spawn Point")]
    [SerializeField] private Transform _bulletSpawnPoint;

    [Header("Audio")]
    [SerializeField] private AudioClip _reloadSound;
    [SerializeField] private AudioClip _shootingSound;
    [SerializeField] private AudioSource _weaponAudioSource;

    [Header("Recoil")]
    [SerializeField] private float _recoilBloom;
    [SerializeField] private float _recoilYawDrift;
    [SerializeField] private float _recoilPitchDrift;
    [SerializeField] private float _bloomPerShot;
    [SerializeField] private float _verticalFactor;

    [Header("Aiming")]
    [SerializeField] private Camera _mainCam;
    [Tooltip("Mask cho ray từ con trỏ. Chỉ collider có HitZone mới được tính nên để Everything cũng được")]
    [SerializeField] private LayerMask _cursorAimMask;
    [SerializeField] private float _cursorAimDistance = 200f;
    [Tooltip("Bật: ngắm vào TÂM của HitZone dưới con trỏ. Tắt: ngắm đúng điểm con trỏ chạm")]
    [SerializeField] private bool _snapToZoneCenter = true;
    [SerializeField] private LayeredAimRotation _aimRotation;

    [Header("Ownership")]
    [SerializeField] private Domain _ownerDomain = Domain.Player;

    [Header("Model")]
    [SerializeField] private Transform _modelHolder;
    private WeaponView _view;
    public Transform LeftGrip => _view != null ? _view.LeftGrip : null;

    public float _aimProgress;
    private int _currentAmmoAmount;
    private float _nearestAvailableShootingTime;
    private float _lastShotTime;
    private float _cooldownTime;
    private bool _isReloading;
    private bool _isAiming;
    private float _effectiveSpread;
    private float _baseSpread;
    private bool _hasWeapon;
    private bool _ammoInitialized;
    private bool _isBursting;

    private static readonly RaycastHit[] _aimHits = new RaycastHit[16];

    private bool UsesInfiniteAmmo => !_useBackpackAmmo || CheatFlags.InfiniteAmmo;
    public bool HasWeapon => _hasWeapon;
    public float CurrentRange => _hasWeapon ? _usingGun.EffectiveStats.CurrentRange : 0f;
    public WeaponHoldType HoldType => _usingGun.BaseStats != null ? _usingGun.BaseStats.HoldType : WeaponHoldType.Pistol;
    private void Awake()
    {
        _hasWeapon = _usingGun.BaseStats != null;
        if (_hasWeapon)
        {
            _usingGun.WeaponBasicSetup();
            _cooldownTime = CalculateCooldownTime(_usingGun.EffectiveStats.CurrentFireRate);
        }
        if (_weaponAudioSource == null) _weaponAudioSource = GetComponent<AudioSource>();
        if (_mainCam == null) _mainCam = Camera.main;
        _isReloading = false;
        _aimProgress = 0f;

        // Kiểu balo: băng đạn bắt đầu rỗng, SetWeapon (từ ô trang bị) sẽ nạp từ balo. Kiểu cũ: đầy băng.
        if (!_ammoInitialized)
            _currentAmmoAmount = (_hasWeapon && !_useBackpackAmmo) ? _usingGun.EffectiveStats.CurrentMagazineCapacity : 0;

        Bus<BulletAmmountChange>.Raise(new BulletAmmountChange(this));
    }

    void Update()
    {
        if (!_hasWeapon) return;
        UpdateAimProgress();
        UpdateSpread();
    }
    private void OnEnable()
    {
        Bus<Reload>.OnEvent += HandleReload;
        Bus<AttackTriggered>.OnEvent += HandleShoot;
        Bus<Aim>.OnEvent += HandleAim;
    }
    private void OnDisable()
    {
        Bus<Reload>.OnEvent -= HandleReload;
        Bus<AttackTriggered>.OnEvent -= HandleShoot;
        Bus<Aim>.OnEvent -= HandleAim;
        if (_isReloading) Bus<ReloadStarted>.Raise(new ReloadStarted(0f));   // đổi súng giữa chừng: hủy thanh reload
        _isReloading = false;
        _isAiming = false;
        _aimProgress = 0f;
        StopAllCoroutines();
        _isBursting = false;
    }

    // ------------------------------------------------------------------ Trang bị
    /// <summary>
    /// Đổi súng từ ô trang bị. Đạn trong băng súng cũ trả về balo, súng mới nạp đầy băng từ balo
    /// (hết đạn thì băng rỗng, phải nhặt thêm). Loại đạn lấy từ FireArmsBaseStats.CompatibleAmmo nếu có.
    /// </summary>
    public void SetWeapon(FireArmsBaseStats stats)
    {
        StopAllCoroutines();
        _isBursting = false;
        if (_isReloading) Bus<ReloadStarted>.Raise(new ReloadStarted(0f));
        _isReloading = false;

        ReturnMagazineToBackpack();

        _usingGun.SetBaseStats(stats);
        SwapModel(stats);
        if (stats != null && stats.CompatibleAmmo != null) _usingBullet.BaseStats = stats.CompatibleAmmo[0];
        _hasWeapon = stats != null;
        _ammoInitialized = true;

        if (_hasWeapon)
        {
            _usingGun.WeaponBasicSetup();
            CalculateCooldownTime(_usingGun.EffectiveStats.CurrentFireRate);
            _currentAmmoAmount = TakeAmmo(_usingGun.EffectiveStats.CurrentMagazineCapacity);
        }
        else _currentAmmoAmount = 0;

        Bus<BulletAmmountChange>.Raise(new BulletAmmountChange(this));
    }

    // ------------------------------------------------------------------ Đạn dự trữ trong balo
    private Inventory GetBackpack()
    {
        InventoryOwner owner = InventoryOwner.PlayerBackpack;
        return owner != null ? owner.Inventory : null;
    }

    /// <summary>Lấy tối đa 'amount' viên từ balo. Trả về số viên lấy được.</summary>
    private int TakeAmmo(int amount)
    {
        if (amount <= 0) return 0;
        if (UsesInfiniteAmmo) return amount;
        Inventory inv = GetBackpack();
        AmmoBaseStats def = _usingBullet.BaseStats;
        if (inv == null || def == null) return 0;
        return inv.RemoveItem(def, amount);
    }

    public void ReturnMagazineToBackpack()
    {
        if (!_useBackpackAmmo || _currentAmmoAmount <= 0) return;
        Inventory inv = GetBackpack();
        AmmoBaseStats def = _usingBullet.BaseStats;
        if (inv == null || def == null) return;

        int leftover = inv.AddItem(new ItemInstance(def, _currentAmmoAmount, 1f));
        if (leftover > 0) Debug.LogWarning($"Balo đầy: mất {leftover} viên đạn trong băng khi đổi súng");
        _currentAmmoAmount = 0;
    }

    public int GetReserveBulletAmount()
    {
        if (UsesInfiniteAmmo) return -1;
        Inventory inv = GetBackpack();
        AmmoBaseStats def = _usingBullet.BaseStats;
        if (inv == null || def == null) return 0;
        return inv.CountItem(def);
    }

    // ------------------------------------------------------------------ Reload
    public void HandleReload(Reload reloadEvent)
    {
        if (!_hasWeapon || _isReloading || _isBursting) return;
        if (_currentAmmoAmount >= _usingGun.EffectiveStats.CurrentMagazineCapacity) return;   // băng đã đầy
        if (GetReserveBulletAmount() == 0) return;                                            // hết đạn dự trữ
        StartCoroutine(ReloadCoroutine());
    }
    public IEnumerator ReloadCoroutine()
    {
        float reloadTime = Mathf.Max(0.01f, _usingGun.EffectiveStats.CurrentReloadTime);
        if (_weaponAudioSource != null && _reloadSound != null) _weaponAudioSource.PlayOneShot(_reloadSound);
        _isReloading = true;
        Bus<ReloadStarted>.Raise(new ReloadStarted(reloadTime));

        float elapsedTime = 0f;
        while (elapsedTime < reloadTime)
        {
            elapsedTime += Time.deltaTime;
            yield return null;
        }

        // Trừ đạn khỏi balo lúc reload XONG (đổi súng giữa chừng thì chưa mất đạn)
        int need = _usingGun.EffectiveStats.CurrentMagazineCapacity - _currentAmmoAmount;
        _currentAmmoAmount += TakeAmmo(need);
        Bus<BulletAmmountChange>.Raise(new BulletAmmountChange(this));
        _isReloading = false;
    }

    public void HandleShoot(AttackTriggered shootEvent)
    {
        if (!_hasWeapon || _usingBullet.BaseStats == null) return;
        if (Time.time < _nearestAvailableShootingTime || _isReloading || _isBursting)
        {
            return;
        }

        FireMode mode = _usingGun.BaseStats.FireMode;
        // Manual / Burst chỉ nhận lần bấm đầu tiên, giữ chuột không bắn tiếp
        if (mode != FireMode.Auto && !shootEvent._isFirstPress) return;

        _nearestAvailableShootingTime = Time.time + _cooldownTime;
        if (_currentAmmoAmount <= 0)
        {
            Bus<Reload>.Raise();
            return;
        }

        if (mode == FireMode.Burst) StartCoroutine(BurstCoroutine());
        else FireOneShot();
    }

    /// <summary>Một phát bắn: spawn đạn, tiếng động, trừ đạn, âm thanh, giật.</summary>
    private void FireOneShot()
    {
        _lastShotTime = Time.time;
        Vector3 gunDirection = GetShotDirection(_bulletSpawnPoint.position);
        BulletManager.Instance.Spawn(_bulletSpawnPoint.position, gunDirection, _usingBullet.BaseStats.Speed * _usingGun.BaseStats.BulletSpeed, _usingGun.EffectiveStats.CurrentRange, CalculateShootingDamage(), _usingBullet.BaseStats, _ownerDomain, _usingGun.EffectiveStats.CurrentCritDamageMultiplier, _usingGun.EffectiveStats.CurrentChanceToBleed);
        NoiseEmitted.Emit(_bulletSpawnPoint.position, _usingGun.BaseStats.SoundRange, _ownerDomain);
        if (!CheatFlags.InfiniteAmmo)
        {
            _currentAmmoAmount--;
            Bus<BulletAmmountChange>.Raise(new BulletAmmountChange(this));
        }
        if (_weaponAudioSource != null && _shootingSound != null) _weaponAudioSource.PlayOneShot(_shootingSound);
        if (!CheatFlags.NoRecoil) ApplyRecoilKick();
    }

    private IEnumerator BurstCoroutine()
    {
        _isBursting = true;
        int count = Mathf.Max(1, _usingGun.BaseStats.BurstCount);
        float interval = Mathf.Max(0.01f, _usingGun.BaseStats.BurstInterval);
        for (int i = 0; i < count; i++)
        {
            if (!_hasWeapon || _isReloading || _currentAmmoAmount <= 0) break;   // hết đạn giữa loạt thì dừng
            FireOneShot();
            if (i < count - 1) yield return new WaitForSeconds(interval);
        }
        _nearestAvailableShootingTime = Time.time + _cooldownTime;   // cooldown tính từ lúc kết thúc loạt
        _isBursting = false;
    }
    public void HandleAim(Aim aimEvent)
    {
        _isAiming = aimEvent._isAiming;
    }
    private void UpdateAimProgress()
    {
        bool wantsAim = _isAiming && !_isReloading;

        float adsTime = Mathf.Max(0.01f, _usingGun.EffectiveStats.CurrentADSTime);
        float target = wantsAim ? 1f : 0f;
        float speed = wantsAim ? 1f / adsTime
                               : 2.5f / adsTime;

        _aimProgress = Mathf.MoveTowards(_aimProgress, target, speed * Time.deltaTime);
        _baseSpread = Mathf.Lerp(_usingGun.EffectiveStats.CurrentHipFireSpread, _usingGun.EffectiveStats.CurrentADSSpread, _aimProgress);
    }
    private void UpdateSpread()
    {
        if (Time.time - _lastShotTime >= _usingGun.BaseStats.RecoilRecoveryDelay)
        {
            _recoilBloom = Mathf.MoveTowards(_recoilBloom, 0, _usingGun.BaseStats.RecoilRecoverySpeed * Time.deltaTime);
            _recoilYawDrift = Mathf.MoveTowards(_recoilYawDrift, 0, _usingGun.BaseStats.RecoilRecoverySpeed * Time.deltaTime);
            _recoilPitchDrift = Mathf.MoveTowards(_recoilPitchDrift, 0, _usingGun.BaseStats.RecoilRecoverySpeed * Time.deltaTime);
        }
        _effectiveSpread = Mathf.Clamp((_baseSpread + _recoilBloom), 0, _usingGun.BaseStats.MaxSpread);
    }
    private void ApplyRecoilKick()
    {
        GunCurrentStats s = _usingGun.EffectiveStats;
        float aimMult = Mathf.Lerp(1f, _usingGun.BaseStats.RecoilADSCoefficient, _aimProgress);
        float kick = _usingGun.BaseStats.RecoilToDegreesCoefficient * aimMult;

        _recoilBloom += _bloomPerShot * aimMult;
        _recoilPitchDrift = Mathf.Clamp(_recoilPitchDrift + s.CurrentVerticalRecoil * kick, -_usingGun.BaseStats.MaxSpread, _usingGun.BaseStats.MaxSpread);
        _recoilYawDrift = Mathf.Clamp(_recoilYawDrift + Random.Range(-1f, 1f) * s.CurrentHorizontalRecoil * kick, -_usingGun.BaseStats.MaxSpread, _usingGun.BaseStats.MaxSpread);

        _effectiveSpread = Mathf.Clamp(_baseSpread + _recoilBloom, 0f, _usingGun.BaseStats.MaxSpread);
    }

    /// <summary>
    /// Hướng đạn = hướng tới điểm ngắm (đầu/thân địch dưới con trỏ, hoặc hướng nòng nếu không có)
    ///           + lệch ngẫu nhiên trong nón spread + drift của recoil.
    /// </summary>
    private Vector3 GetShotDirection(Vector3 origin)
    {
        Vector3 baseDir = _aimRotation.GunForward;
        if (TryGetAimPoint(origin, out Vector3 aimPoint))
        {
            baseDir = (aimPoint - origin).normalized;
        }
        else if (TryGetCursorPlanePoint(origin.y, out Vector3 p))
        {
            Vector3 toCursor = p - origin;
            toCursor.y = 0f;
            // chỉ hội tụ khi thân đã xoay gần tới hướng chuột và chuột không quá sát
            if (toCursor.sqrMagnitude > 1f && Vector3.Angle(baseDir, toCursor) < 20f)
                baseDir = toCursor.normalized;
        }

        if (CheatFlags.NoSpread) return baseDir;

        float half = _effectiveSpread * 0.5f;
        float yaw = Random.Range(-half, half) + _recoilYawDrift;
        float pitch = (Random.Range(-half, half) + _recoilPitchDrift) * _verticalFactor;

        return Quaternion.LookRotation(baseDir) * Quaternion.Euler(-pitch, yaw, 0f) * Vector3.forward;
    }

    private bool TryGetAimPoint(Vector3 origin, out Vector3 point)
    {
        if (CheatFlags.AutoAimHead &&
            HitZone.TryGetNearestHead(origin, _usingGun.EffectiveStats.CurrentRange, _ownerDomain, out HitZone head))
        {
            point = head.AimPoint;
            return true;
        }
        return TryGetCursorAimPoint(out point);
    }

    private bool TryGetCursorAimPoint(out Vector3 point)
    {
        point = default;
        if (_mainCam == null || Mouse.current == null) return false;

        Ray ray = _mainCam.ScreenPointToRay(Mouse.current.position.ReadValue());
        int count = Physics.RaycastNonAlloc(ray, _aimHits, _cursorAimDistance, _cursorAimMask, QueryTriggerInteraction.Ignore);

        float best = float.MaxValue;
        HitZone bestZone = null;
        Vector3 bestPoint = default;
        for (int i = 0; i < count; i++)
        {
            if (!_aimHits[i].collider.TryGetComponent(out HitZone zone)) continue;
            if (zone.Owner == null || zone.Owner.GetDomain() == _ownerDomain) continue;
            if (_aimHits[i].distance < best)
            {
                best = _aimHits[i].distance;
                bestZone = zone;
                bestPoint = _aimHits[i].point;
            }
        }

        if (bestZone == null) return false;
        point = _snapToZoneCenter ? bestZone.AimPoint : bestPoint;
        return true;
    }
    public float CalculateCooldownTime(float fireRate, float modifier = 0)
    {
        _cooldownTime = 1f / (fireRate + modifier);
        return _cooldownTime;
    }
    public float CalculateShootingDamage(float modifier = 0)
    {
        return _usingGun.EffectiveStats.CurrentDamage * _usingBullet.BaseStats.DamageCoefficient + modifier;
    }
    public float AimProgress => _aimProgress;
    public float SpeedMultiplier
    {
        get
        {
            if (!_hasWeapon || !isActiveAndEnabled) return 1f;
            float hip = _usingGun.BaseStats.MovementSpeedCoefficient;
            float ads = _usingGun.BaseStats.ADSMovementCoefficient;
            return hip * Mathf.Lerp(1, ads, _aimProgress);
        }
    }
    public int GetCurrentBulletAmount()
    {
        return _currentAmmoAmount;
    }
    public FireMode GetFireMode()
    {
        return (_usingGun == null) ? FireMode.Manual : _usingGun.BaseStats.FireMode;
    }
    private bool TryGetCursorPlanePoint(float height, out Vector3 point)
    {
        point = default;
        if (_mainCam == null || Mouse.current == null) return false;
        Ray ray = _mainCam.ScreenPointToRay(Mouse.current.position.ReadValue());
        var plane = new Plane(Vector3.up, new Vector3(0f, height, 0f));
        if (!plane.Raycast(ray, out float enter)) return false;
        point = ray.GetPoint(enter);
        return true;
    }
    private void SwapModel(FireArmsBaseStats stats)
    {
        if (_view != null) Destroy(_view.gameObject);
        _view = null;
        if (stats == null || stats.ViewPrefab == null) return;

        _view = Instantiate(stats.ViewPrefab, _modelHolder);
        _view.transform.SetLocalPositionAndRotation(Vector3.zero, Quaternion.identity);
        _bulletSpawnPoint = _view.Muzzle;
    }
}