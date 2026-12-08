using UnityEngine;
using UnityEngine.UI;

public class CrosshairController : MonoBehaviour
{
    [Header("Components")]
    [SerializeField] private RectTransform _crosshairRectTransform;
    [SerializeField] private Image _crosshairImage;
    [SerializeField] private CanvasGroup _crosshairCanvasGroup;

    [Tooltip("Kéo PlayerGunBehavior (hoặc bất kỳ script implement IAimSource) vào đây")]
    [SerializeField] private MonoBehaviour _aimSourceBehaviour;

    [Header("Target Settings")]
    [SerializeField] private Vector3 _targetScale;
    [SerializeField] private Color _targetColor;
    [SerializeField] private Vector3 _targetRotation;

    private Vector3 _originalScale;
    private Color _originalColor;
    private Vector3 _originalRotation;

    private IAimSource _aimSource;
    private bool _hiddenByWeapon;
    private bool _hiddenByInventory;

    private void Awake()
    {
        // Không dùng ??= với UnityEngine.Object: trong Editor field chưa gán là "fake null" nên ??= không chạy
        if (_crosshairRectTransform == null) _crosshairRectTransform = GetComponent<RectTransform>();
        if (_crosshairImage == null) _crosshairImage = GetComponent<Image>();
        if (_crosshairCanvasGroup == null) _crosshairCanvasGroup = GetComponent<CanvasGroup>();
        _aimSource = _aimSourceBehaviour as IAimSource;
        if (_aimSource == null)
        {
            Debug.LogError("CrosshairController: chưa gán IAimSource hợp lệ");
        }
    }
    private void Start()
    {
        _originalScale = _crosshairRectTransform.localScale;
        _originalColor = _crosshairImage.color;
        _originalRotation = _crosshairRectTransform.eulerAngles;
        _targetColor.a = 1f;
    }
    private void LateUpdate()
    {
        if (_aimSource == null) return;
        float p = _aimSource.AimProgress;
        _crosshairRectTransform.localScale = Vector3.Lerp(_originalScale, _targetScale, p);
        _crosshairImage.color = Color.Lerp(_originalColor, _targetColor, p);

        float z = Mathf.LerpAngle(_originalRotation.z, _targetRotation.z, p);
        _crosshairRectTransform.localRotation = Quaternion.Euler(0f, 0f, z);
    }
    public void HandleWeaponSwitch(WeaponSwitch args)
    {
        if (args._switchToWeapon != null)
        {
            _hiddenByWeapon = false;
            _aimSource = args._switchToWeapon;
        }
        else
        {
            _hiddenByWeapon = true;
        }
        ApplyVisibility();
    }
    private void HandleInventoryState(InventoryStateChanged args)
    {
        _hiddenByInventory = args._isOpen;
        ApplyVisibility();
    }
    // Hai nguồn ẩn độc lập (đổi sang cận chiến, mở inventory) nên đóng inventory không làm hiện crosshair khi đang cầm gậy
    private void ApplyVisibility()
    {
        _crosshairCanvasGroup.alpha = (_hiddenByWeapon || _hiddenByInventory) ? 0f : 1f;
    }
    public void ShowCrosshair() { _hiddenByWeapon = false; ApplyVisibility(); }
    public void HideCrosshair() { _hiddenByWeapon = true; ApplyVisibility(); }
    private void OnEnable()
    {
        Bus<WeaponSwitch>.OnEvent += HandleWeaponSwitch;
        Bus<InventoryStateChanged>.OnEvent += HandleInventoryState;
    }
    private void OnDisable()
    {
        Bus<WeaponSwitch>.OnEvent -= HandleWeaponSwitch;
        Bus<InventoryStateChanged>.OnEvent -= HandleInventoryState;
    }
}
