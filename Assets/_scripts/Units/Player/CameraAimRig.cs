using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>
/// Mỏ neo cho Cinemachine bám theo (Tracking Target).
/// Vị trí = Player (bám cứng, không trễ) + offset nhỏ lệch về phía chuột.
/// Offset tối đa tỉ lệ với tầm bắn (CurrentRange) của vũ khí đang cầm và luôn bị chặn trần,
/// nên Player luôn là gốc của camera, offset chỉ là phần thêm.
/// </summary>
[DefaultExecutionOrder(-100)]
public class CameraAimRig : MonoBehaviour
{
    [Header("References")]
    [Tooltip("Transform của Player (PlayerCapsule)")]
    [SerializeField] private Transform _target;
    [SerializeField] private Camera _mainCamera;
    [Tooltip("Súng đang cầm lúc bắt đầu (súng chính). Sau đó tự đổi theo Bus<WeaponSwitch>")]
    [SerializeField] private PlayerGunBehavior _primaryGun;
    [SerializeField] private float _heightOffset = 1.375f;

    [Header("Offset theo tầm bắn")]
    [Tooltip("Offset tối đa (m) = CurrentRange x hệ số này. Súng tầm 17 x 0.35 = ~6m")]
    [SerializeField] private float _offsetPerRange = 0.35f;
    [Tooltip("Cận chiến / không có súng: dùng tầm này để tính offset")]
    [SerializeField] private float _meleeRange = 4f;
    [Tooltip("Offset tối thiểu (m)")]
    [SerializeField] private float _minOffset = 1.5f;
    [Tooltip("Trần offset (m). Đảm bảo Player luôn nằm trong màn hình dù súng tầm rất xa")]
    [SerializeField] private float _maxOffsetCap = 9f;
    [Tooltip("Tỉ lệ offset dọc / ngang. Camera nghiêng 45 độ, màn hình 16:9 thì ~0.8 là vừa khít")]
    [SerializeField] private float _verticalRatio = 0.8f;

    [Header("Cảm giác")]
    [Tooltip("Chuột nằm trong vùng này quanh tâm màn hình (0-1) thì camera không lệch")]
    [Range(0f, 0.5f)][SerializeField] private float _deadZone = 0.1f;
    [Tooltip("Thời gian làm mượt CHỈ của offset (giây). Vị trí Player không bị làm trễ")]
    [SerializeField] private float _smoothTime = 0.15f;

    [Header("Aim (giữ chuột phải)")]
    [SerializeField] private float _aimMultiplier = 1.4f;
    [SerializeField] private float _aimBlendSpeed = 6f;

    private PlayerGunBehavior _currentGun;
    private Vector3 _offset;
    private Vector3 _velocity;
    private float _currentMultiplier = 1f;
    private bool _isAiming;
    private bool _active = true;

    private void Awake()
    {
        if (_mainCamera == null) _mainCamera = Camera.main;
        _currentGun = _primaryGun;
    }

    private void OnEnable()
    {
        Bus<Aim>.OnEvent += HandleAim;
        Bus<WeaponSwitch>.OnEvent += HandleWeaponSwitch;
        Bus<InventoryStateChanged>.OnEvent += HandleInventoryState;
        Bus<GameOver>.OnEvent += HandleGameOver;
    }

    private void OnDisable()
    {
        Bus<Aim>.OnEvent -= HandleAim;
        Bus<WeaponSwitch>.OnEvent -= HandleWeaponSwitch;
        Bus<InventoryStateChanged>.OnEvent -= HandleInventoryState;
        Bus<GameOver>.OnEvent -= HandleGameOver;
    }

    private void Start() => SnapToTarget();

    private void LateUpdate()
    {
        if (_target == null) return;

        float targetMult = _isAiming ? _aimMultiplier : 1f;
        _currentMultiplier = Mathf.Lerp(_currentMultiplier, targetMult, 1f - Mathf.Exp(-_aimBlendSpeed * Time.deltaTime));

        Vector3 desired = _active ? GetDesiredOffset() * _currentMultiplier : Vector3.zero;
        _offset = Vector3.SmoothDamp(_offset, desired, ref _velocity, Mathf.Max(0.0001f, _smoothTime));

        // Player cộng thẳng, KHÔNG qua làm mượt: Player đi tới đâu rig theo tới đó
        transform.position = _target.position + Vector3.up * _heightOffset + _offset;
    }

    /// <summary>Tầm tối đa (m) của offset theo vũ khí đang cầm.</summary>
    private float GetReach()
    {
        float range = (_currentGun != null && _currentGun.HasWeapon) ? _currentGun.CurrentRange : _meleeRange;
        return Mathf.Clamp(range * _offsetPerRange, _minOffset, _maxOffsetCap);
    }

    private Vector3 GetDesiredOffset()
    {
        if (_mainCamera == null || Mouse.current == null) return Vector3.zero;

        Vector2 mouse = Mouse.current.position.ReadValue();
        Vector2 half = new Vector2(Screen.width, Screen.height) * 0.5f;
        if (half.x <= 0f || half.y <= 0f) return Vector3.zero;
        Vector2 v = new Vector2((mouse.x - half.x) / half.x, (mouse.y - half.y) / half.y);

        float m = Mathf.Min(v.magnitude, 1f);
        if (m <= _deadZone) return Vector3.zero;
        v = v.normalized * Mathf.InverseLerp(_deadZone, 1f, m);

        Transform cam = _mainCamera.transform;
        Vector3 right = Vector3.ProjectOnPlane(cam.right, Vector3.up).normalized;
        Vector3 forward = Vector3.ProjectOnPlane(cam.forward, Vector3.up);
        if (forward.sqrMagnitude < 0.0001f) forward = Vector3.ProjectOnPlane(cam.up, Vector3.up);
        forward.Normalize();

        float reach = GetReach();
        Vector3 offset = right * (v.x * reach) + forward * (v.y * reach * _verticalRatio);

        // Sau khi nhân hệ số ngắm vẫn không vượt trần
        return offset;
    }

    public void SnapToTarget()
    {
        if (_target == null) return;
        _offset = Vector3.zero;
        _velocity = Vector3.zero;
        transform.position = _target.position + Vector3.up * _heightOffset;
    }

    private void HandleAim(Aim e) => _isAiming = e._isAiming;

    // switchToWeapon = null nghĩa là đang cầm cận chiến
    private void HandleWeaponSwitch(WeaponSwitch e) => _currentGun = e._switchToWeapon;

    private void HandleInventoryState(InventoryStateChanged e) => _active = !e._isOpen;

    private void HandleGameOver(GameOver _) => _active = false;
}