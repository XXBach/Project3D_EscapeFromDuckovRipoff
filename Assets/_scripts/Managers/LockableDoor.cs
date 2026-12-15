using UnityEngine;

/// <summary>
/// Cửa có bản lề (HingeJoint), mở/đóng bằng phím F qua Interactor (giống InventoryContainer).
/// Khóa: cần chìa KeyItemStats có KeyId trùng Required Key Id nằm trong balo người chơi.
/// Motor của HingeJoint luôn đẩy cửa về góc mở hoặc góc đóng, giới hạn (limits) giữ cửa dừng đúng chỗ.
/// </summary>
[RequireComponent(typeof(Rigidbody), typeof(HingeJoint))]
public class LockableDoor : MonoBehaviour, IInteractable
{
    [Header("Lock")]
    [SerializeField] private bool _isLocked;
    [Tooltip("Trùng với KeyId của chìa. Đang khóa mà để trống = khóa vĩnh viễn (không chìa nào mở được)")]
    [SerializeField] private string _requiredKeyId;
    [Tooltip("Bật: dùng chìa để mở thì mất chìa. Tắt: giữ chìa")]
    [SerializeField] private bool _consumeKey;
    [SerializeField] private bool _startOpen;

    [Header("Hinge")]
    [Tooltip("Góc mở (độ). Âm = mở về phía ngược lại")]
    [SerializeField] private float _openAngle = 90f;
    [SerializeField] private float _motorSpeed = 180f;
    [SerializeField] private float _motorForce = 500f;

    [Header("Prompt")]
    [SerializeField] private string _openPrompt = "Mở cửa";
    [SerializeField] private string _closePrompt = "Đóng cửa";
    [SerializeField] private string _lockedPrompt = "Cửa khóa";
    [SerializeField] private string _needKeyMessage = "Cần chìa khóa";
    [SerializeField] private float _messageDuration = 1.5f;

    private Rigidbody _rb;
    private HingeJoint _hinge;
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
        _hinge = GetComponent<HingeJoint>();
        _rb.interpolation = RigidbodyInterpolation.Interpolate;

        _hinge.useLimits = true;
        _hinge.useMotor = true;
        JointLimits limits = _hinge.limits;
        limits.min = Mathf.Min(0f, _openAngle);
        limits.max = Mathf.Max(0f, _openAngle);
        _hinge.limits = limits;

        _isOpen = _startOpen && !_isLocked;
        ApplyMotor();
    }

    public void Interact(GameObject interactor)
    {
        if (_isLocked && !TryUnlock()) return;
        _isOpen = !_isOpen;
        ApplyMotor();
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

    private void ApplyMotor()
    {
        float dir = Mathf.Sign(_openAngle);
        JointMotor motor = _hinge.motor;
        motor.targetVelocity = (_isOpen ? dir : -dir) * _motorSpeed;
        motor.force = _motorForce;
        motor.freeSpin = false;
        _hinge.motor = motor;
        _rb.WakeUp();       // Rigidbody đang ngủ sẽ không phản ứng với motor
    }

    /// <summary>Gọi từ script khác (công tắc, event...) để khóa lại cửa.</summary>
    public void Lock()
    {
        _isLocked = true;
        if (_isOpen) { _isOpen = false; ApplyMotor(); }
    }
}