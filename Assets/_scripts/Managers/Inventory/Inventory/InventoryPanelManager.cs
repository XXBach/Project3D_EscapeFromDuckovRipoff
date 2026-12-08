using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;

/// <summary>
/// Gắn lên InventoryCanvas. Quản lý tối đa 2 panel: trái = balo người chơi, phải = container ngoài.
/// Tự tạo LeftAnchor/RightAnchor, DragGhost, Tooltip và EventSystem nếu thiếu.
/// </summary>
public class InventoryPanelManager : MonoBehaviour
{
    public static InventoryPanelManager Instance { get; private set; }
    public static bool IsInventoryOpen { get; private set; }

    [Header("Prefabs")]
    [SerializeField] private InventoryPanelView _panelPrefab;     // Prefabs/UI/InventoryView
    [SerializeField] private InventorySlotView _slotPrefab;       // Prefabs/UI/ObjectUI

    [Header("Layout (tùy chọn, để trống sẽ tự tạo)")]
    [SerializeField] private RectTransform _leftAnchor;
    [SerializeField] private RectTransform _rightAnchor;
    [SerializeField] private float _anchorOffsetX = 430f;

    private RectTransform _canvasRect;
    private InventoryPanelView _leftPanel;
    private InventoryPanelView _rightPanel;
    private InventoryOwner _playerOwner;
    private InventoryOwner _equipmentOwner;

    private bool _hasExternalSource;
    private Transform _externalSource;
    private float _externalMaxDistance;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetStatics() { Instance = null; IsInventoryOpen = false; }

    // ------------------------------------------------------------------ Unity
    private void Awake()
    {
        if (Instance != null && Instance != this) { Destroy(this); return; }
        Instance = this;

        Canvas canvas = GetComponentInParent<Canvas>();
        if (canvas == null)
        {
            Debug.LogError("InventoryPanelManager phải nằm trên (hoặc trong) một Canvas", this);
            enabled = false;
            return;
        }
        _canvasRect = (RectTransform)canvas.rootCanvas.transform;

        _leftAnchor = EnsureAnchor(_leftAnchor, "LeftAnchor", -_anchorOffsetX);
        _rightAnchor = EnsureAnchor(_rightAnchor, "RightAnchor", _anchorOffsetX);
        DragGhost.Create(_canvasRect);
        InventoryTooltip.Create(_canvasRect);
        EnsureEventSystem();
    }

    private void OnEnable()
    {
        Bus<ToggleInventoryRequest>.OnEvent += HandleToggle;
        Bus<CloseInventoryRequest>.OnEvent += HandleClose;
        Bus<OpenExternalInventoryRequest>.OnEvent += HandleOpenExternal;
    }

    private void OnDisable()
    {
        Bus<ToggleInventoryRequest>.OnEvent -= HandleToggle;
        Bus<CloseInventoryRequest>.OnEvent -= HandleClose;
        Bus<OpenExternalInventoryRequest>.OnEvent -= HandleOpenExternal;
    }

    private void OnDestroy()
    {
        if (Instance == this) { Instance = null; IsInventoryOpen = false; }
    }

    private void Update()
    {
        if (_rightPanel == null || !_hasExternalSource) return;

        // Vật chứa bị hủy (vd túi loot rỗng) hoặc người chơi đi quá xa -> đóng panel phải
        if (_externalSource == null) { CloseRight(); return; }
        if (_playerOwner == null) return;

        Vector3 d = _playerOwner.transform.position - _externalSource.position;
        d.y = 0f;
        if (d.magnitude > _externalMaxDistance) CloseRight();
    }

    // ------------------------------------------------------------------ Handlers
    private void HandleToggle(ToggleInventoryRequest _)
    {
        if (IsInventoryOpen) CloseAll();
        else OpenBackpack();
    }

    private void HandleClose(CloseInventoryRequest _) => CloseAll();

    private void HandleOpenExternal(OpenExternalInventoryRequest request)
    {
        if (request._inventory == null) return;
        if (!OpenBackpack()) return;               // balo chưa mở thì mở luôn

        if (_rightPanel != null)
        {
            if (_rightPanel.Inventory == request._inventory) return;   // đang mở đúng cái này
            DestroyPanel(ref _rightPanel);                             // thay thế, không bao giờ có panel thứ ba
        }

        _externalSource = request._source;
        _hasExternalSource = request._source != null;
        _externalMaxDistance = request._maxDistance;

        string title = !string.IsNullOrEmpty(request._title) ? request._title
            : (request._inventory.InventoryConfig != null ? request._inventory.InventoryConfig.InventoryName : "Container");
        _rightPanel = SpawnPanel(request._inventory, _rightAnchor, title);
    }

    // ------------------------------------------------------------------ Mở / đóng
    public bool OpenBackpack()
    {
        if (_leftPanel != null) return true;

        InventoryOwner owner = FindPlayerOwner();
        if (owner == null || owner.Inventory == null)
        {
            Debug.LogWarning("InventoryPanelManager: không tìm thấy InventoryOwner đánh dấu 'Is Player Backpack'");
            return false;
        }

        InventoryConfig cfg = owner.Inventory.InventoryConfig;
        InventoryOwner equip = FindEquipmentOwner();
        _leftPanel = SpawnPanel(owner.Inventory, _leftAnchor, cfg != null ? cfg.InventoryName : "Backpack",
            equip != null ? equip.Inventory : null);
        SetOpenState(true);
        return true;
    }

    public void CloseRight()
    {
        DestroyPanel(ref _rightPanel);
        _hasExternalSource = false;
        _externalSource = null;
        if (InventoryTooltip.Instance != null) InventoryTooltip.Instance.Hide();
    }

    public void CloseAll()
    {
        CloseRight();
        DestroyPanel(ref _leftPanel);
        SetOpenState(false);
    }

    // ------------------------------------------------------------------ Truy vấn
    public Inventory GetOtherInventory(Inventory inventory)
    {
        if (_leftPanel == null || _rightPanel == null) return null;
        if (_leftPanel.Inventory == inventory) return _rightPanel.Inventory;
        if (_rightPanel.Inventory == inventory) return _leftPanel.Inventory;
        return null;
    }

    public bool IsInventoryShown(Inventory inventory)
    {
        return (_leftPanel != null && _leftPanel.Inventory == inventory)
            || (_rightPanel != null && _rightPanel.Inventory == inventory);
    }

    // ------------------------------------------------------------------ Helpers
    private void SetOpenState(bool open)
    {
        if (IsInventoryOpen == open) return;
        IsInventoryOpen = open;
        Bus<InventoryStateChanged>.Raise(new InventoryStateChanged(open));
    }

    private InventoryPanelView SpawnPanel(Inventory inventory, RectTransform anchor, string title, Inventory equipment = null)
    {
        InventoryPanelView panel = Instantiate(_panelPrefab, anchor, false);
        var rt = (RectTransform)panel.transform;
        rt.anchoredPosition = Vector2.zero;
        rt.localScale = Vector3.one;
        panel.Bind(inventory, _slotPrefab, title, equipment);
        return panel;
    }

    private static void DestroyPanel(ref InventoryPanelView panel)
    {
        if (panel == null) return;
        panel.gameObject.SetActive(false);     // OnDisable chạy ngay -> hủy đăng ký event
        Destroy(panel.gameObject);
        panel = null;
    }

    private InventoryOwner FindPlayerOwner()
    {
        if (_playerOwner != null) return _playerOwner;
        foreach (InventoryOwner o in FindObjectsByType<InventoryOwner>(FindObjectsSortMode.None))
        {
            if (o.IsPlayerBackpack) { _playerOwner = o; break; }
        }
        return _playerOwner;
    }

    private InventoryOwner FindEquipmentOwner()
    {
        if (_equipmentOwner != null) return _equipmentOwner;
        foreach (InventoryOwner o in FindObjectsByType<InventoryOwner>(FindObjectsSortMode.None))
        {
            if (o.IsPlayerEquipment) { _equipmentOwner = o; break; }
        }
        return _equipmentOwner;
    }

    /// <summary>Balo &lt;-&gt; trang bị (cùng nằm trong panel trái). Dùng cho chuột phải: lắp / tháo nhanh.</summary>
    public Inventory GetEquipmentCounterpart(Inventory inventory)
    {
        if (_leftPanel == null || _playerOwner == null || _equipmentOwner == null) return null;
        if (inventory == _equipmentOwner.Inventory) return _playerOwner.Inventory;
        if (inventory == _playerOwner.Inventory) return _equipmentOwner.Inventory;
        return null;
    }

    private RectTransform EnsureAnchor(RectTransform existing, string anchorName, float x)
    {
        if (existing != null) return existing;
        var go = new GameObject(anchorName, typeof(RectTransform));
        var rt = (RectTransform)go.transform;
        rt.SetParent(_canvasRect, false);
        rt.anchorMin = rt.anchorMax = rt.pivot = new Vector2(0.5f, 0.5f);
        rt.anchoredPosition = new Vector2(x, 0f);
        rt.sizeDelta = Vector2.zero;
        return rt;
    }

    private static void EnsureEventSystem()
    {
        EventSystem es = FindFirstObjectByType<EventSystem>();
        if (es == null) es = new GameObject("EventSystem", typeof(EventSystem)).GetComponent<EventSystem>();

        if (es.GetComponent<InputSystemUIInputModule>() == null)
        {
            BaseInputModule old = es.GetComponent<BaseInputModule>();
            if (old != null) Destroy(old);                     // StandaloneInputModule cũ không chạy với Input System mới
            var module = es.gameObject.AddComponent<InputSystemUIInputModule>();
            module.AssignDefaultActions();
        }
    }
}
