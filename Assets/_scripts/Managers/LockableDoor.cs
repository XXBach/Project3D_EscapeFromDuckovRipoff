using UnityEngine;

/// <summary>
/// Cửa xoay quanh pivot của chính object này (không dùng Joint), mở/đóng bằng phím F qua Interactor.
/// Khóa: cần chìa KeyItemStats có KeyId trùng Required Key Id nằm trong balo người chơi.
/// Rigidbody kinematic giúp collider của cửa di chuyển đúng với vật lý (Player không đi xuyên qua).
/// </summary>
[RequireComponent(typeof(Rigidbody))]
public class LockableDoor : MonoBehaviour, IInteractable
{
    [Header("Lock")]
    [SerializeField] private bool _isLocked;
    [Tooltip("Trùng với KeyId của chìa. Đang khóa mà để trống = khóa vĩnh viễn (không chìa nào mở được)")]
    [SerializeField] private string _requiredKeyId;
    [Tooltip("Bật: dùng chìa để mở thì mất chìa. Tắt: giữ chìa")]
    [SerializeField] private bool _consumeKey;
    [SerializeField] private bool _startOpen;

    [Header("Rotation")]
    [Tooltip("Góc mở (độ) quanh trục Y local của pivot. Âm = mở về phía ngược lại")]
    [SerializeField] private float _openAngle = 90f;
    [Tooltip("Tốc độ xoay (độ/giây)")]
    [SerializeField] private float _openSpeed = 150f;

    [Header("Prompt")]
    [SerializeField] private string _openPrompt = "Mở cửa";
    [SerializeField] private string _closePrompt = "Đóng cửa";
    [SerializeField] private string _lockedPrompt = "Cửa khóa";
    [SerializeField] private string _needKeyMessage = "Cần chìa khóa";
    [SerializeField] private float _messageDuration = 1.5f;

    private Rigidbody _rb;
    private Quaternion _closedLocalRotation;
    private float _currentAngle;
    private bool _isOpen;
    private string _message;
    private float _messageUntil;

    public string InteractionPrompt
    {
        get
        {
            if (Time.time < _messageUntil) return _message;
            if (_isLocked) return _lockedPrompt;
            return _isOpen ? _closePrompt : _openPrompt;
        }
    }

    // Luôn true để người chơi vẫn thấy gợi ý "Cửa khóa" và bấm F được (Interactor bỏ qua vật có CanInteract = false)
    public bool CanInteract => true;

    private void Awake()
    {
        _rb = GetComponent<Rigidbody>();
        _rb.isKinematic = true;
        _rb.interpolation = RigidbodyInterpolation.Interpolate;

        _closedLocalRotation = transform.localRotation;
        _isOpen = _startOpen && !_isLocked;
        _currentAngle = _isOpen ? _openAngle : 0f;
        ApplyRotation();
    }

    private void FixedUpdate()
    {
        float target = _isOpen ? _openAngle : 0f;
        if (Mathf.Approximately(_currentAngle, target)) return;

        _currentAngle = Mathf.MoveTowards(_currentAngle, target, _openSpeed * Time.fixedDeltaTime);
        ApplyRotation();
    }

    private void ApplyRotation()
    {
        Quaternion parent = transform.parent != null ? transform.parent.rotation : Quaternion.identity;
        _rb.MoveRotation(parent * _closedLocalRotation * Quaternion.Euler(0f, _currentAngle, 0f));
    }

    public void Interact(GameObject interactor)
    {
        if (_isLocked && !TryUnlock()) { Bus<Interacting>.Raise(new Interacting(false)); return; }
        _isOpen = !_isOpen;
        Bus<Interacting>.Raise(new Interacting(true));
    }

    private bool TryUnlock()
    {
        Inventory backpack = InventoryOwner.PlayerBackpack != null ? InventoryOwner.PlayerBackpack.Inventory : null;
        KeyStats key = FindKey(backpack);
        if (key == null)
        {
            _message = _needKeyMessage;
            _messageUntil = Time.time + _messageDuration;
            return false;
        }

        if (_consumeKey) backpack.RemoveItem(key, 1);
        _isLocked = false;
        return true;
    }

    private KeyStats FindKey(Inventory inventory)
    {
        if (inventory == null || string.IsNullOrEmpty(_requiredKeyId)) return null;
        ItemInstance[] items = inventory.GetItems();
        for (int i = 0; i < items.Length; i++)
        {
            if (items[i] != null && items[i].Definition is KeyStats k && k.KeyID == _requiredKeyId) return k;
        }
        return null;
    }

    /// <summary>Gọi từ script khác (công tắc, event...) để khóa lại cửa.</summary>
    public void Lock()
    {
        _isLocked = true;
        _isOpen = false;
    }
}