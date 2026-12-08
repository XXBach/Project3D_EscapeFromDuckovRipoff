using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Một panel hiển thị một Inventory. Tự dựng bố cục: Title (trên, giữa) + hàng trang bị (tùy chọn)
/// + Viewport có cuộn + Content chứa lưới slot. Chiều cao co giãn theo số hàng, tối đa _maxPanelHeight.
/// </summary>
public class InventoryPanelView : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI _title;

    [Header("Layout")]
    [SerializeField] private Vector2 _cellSize = new Vector2(80f, 80f);
    [SerializeField] private Vector2 _spacing = new Vector2(6f, 6f);
    [SerializeField] private float _padding = 16f;
    [SerializeField] private float _titleHeight = 56f;
    [SerializeField] private float _titleFontSize = 28f;
    [Tooltip("Cao hơn mức này thì panel dừng lại và nội dung cuộn được")]
    [SerializeField] private float _maxPanelHeight = 800f;
    [SerializeField] private float _scrollSensitivity = 30f;

    [Header("Equipment Row")]
    [SerializeField] private float _equipmentLabelHeight = 22f;
    [SerializeField] private float _equipmentFontSize = 14f;
    [SerializeField] private float _sectionGap = 8f;

    private readonly List<InventorySlotView> _slots = new List<InventorySlotView>();
    private readonly List<InventorySlotView> _equipSlots = new List<InventorySlotView>();
    private Inventory _inventory;
    private string _baseTitle;

    private RectTransform _rootRect;
    private RectTransform _background;
    private RectTransform _viewport;
    private RectTransform _content;
    private RectTransform _equipRow;
    private GridLayoutGroup _grid;
    private ScrollRect _scroll;
    private bool _layoutBuilt;

    public Inventory Inventory => _inventory;

    private void Awake() => BuildLayout();

    private void OnEnable() => Bus<InventoryChanged>.OnEvent += HandleInventoryChanged;
    private void OnDisable() => Bus<InventoryChanged>.OnEvent -= HandleInventoryChanged;

    private void BuildLayout()
    {
        if (_layoutBuilt) return;

        _rootRect = (RectTransform)transform;
        _rootRect.anchorMin = _rootRect.anchorMax = _rootRect.pivot = new Vector2(0.5f, 0.5f);

        GridLayoutGroup oldGrid = GetComponentInChildren<GridLayoutGroup>(true);
        if (oldGrid == null)
        {
            Debug.LogError("InventoryPanelView: prefab thiếu object nền (InventoryPanel có GridLayoutGroup)", this);
            return;
        }
        _background = (RectTransform)oldGrid.transform;
        oldGrid.enabled = false;
        Destroy(oldGrid);

        if (_title == null) _title = GetComponentInChildren<TextMeshProUGUI>(true);

        Stretch(_background, Vector2.zero, Vector2.zero);

        var viewportGo = new GameObject("Viewport", typeof(RectTransform), typeof(RectMask2D));
        _viewport = (RectTransform)viewportGo.transform;
        _viewport.SetParent(_background, false);
        Stretch(_viewport, new Vector2(_padding, _padding), new Vector2(-_padding, -(_titleHeight + _padding * 0.5f)));

        var contentGo = new GameObject("Content", typeof(RectTransform), typeof(GridLayoutGroup), typeof(ContentSizeFitter));
        _content = (RectTransform)contentGo.transform;
        _content.SetParent(_viewport, false);
        _content.anchorMin = new Vector2(0f, 1f);
        _content.anchorMax = new Vector2(1f, 1f);
        _content.pivot = new Vector2(0.5f, 1f);
        _content.anchoredPosition = Vector2.zero;
        _content.sizeDelta = Vector2.zero;

        _grid = contentGo.GetComponent<GridLayoutGroup>();
        _grid.cellSize = _cellSize;
        _grid.spacing = _spacing;
        _grid.startCorner = GridLayoutGroup.Corner.UpperLeft;
        _grid.childAlignment = TextAnchor.UpperCenter;
        _grid.constraint = GridLayoutGroup.Constraint.FixedColumnCount;

        var fitter = contentGo.GetComponent<ContentSizeFitter>();
        fitter.horizontalFit = ContentSizeFitter.FitMode.Unconstrained;
        fitter.verticalFit = ContentSizeFitter.FitMode.PreferredSize;

        _scroll = _background.gameObject.AddComponent<ScrollRect>();
        _scroll.viewport = _viewport;
        _scroll.content = _content;
        _scroll.horizontal = false;
        _scroll.vertical = true;
        _scroll.movementType = ScrollRect.MovementType.Clamped;
        _scroll.scrollSensitivity = _scrollSensitivity;
        _scroll.inertia = false;

        if (_title != null)
        {
            RectTransform t = _title.rectTransform;
            t.SetParent(_rootRect, false);
            t.SetAsLastSibling();
            t.anchorMin = new Vector2(0f, 1f);
            t.anchorMax = new Vector2(1f, 1f);
            t.pivot = new Vector2(0.5f, 1f);
            t.anchoredPosition = new Vector2(0f, -_padding * 0.5f);
            t.sizeDelta = new Vector2(-_padding * 2f, _titleHeight);
            _title.alignment = TextAlignmentOptions.Center;
            _title.fontSize = _titleFontSize;
            _title.enableAutoSizing = false;
            _title.overflowMode = TextOverflowModes.Ellipsis;
            _title.raycastTarget = false;
        }

        _layoutBuilt = true;
    }

    private static void Stretch(RectTransform rt, Vector2 offsetMin, Vector2 offsetMax)
    {
        rt.anchorMin = Vector2.zero;
        rt.anchorMax = Vector2.one;
        rt.offsetMin = offsetMin;
        rt.offsetMax = offsetMax;
    }

    /// <param name="equipment">Truyền inventory trang bị để hiện hàng ô trang bị phía trên lưới (chỉ panel trái). Không dùng thì để null.</param>
    public void Bind(Inventory inventory, InventorySlotView slotPrefab, string title, Inventory equipment = null)
    {
        BuildLayout();
        _inventory = inventory;
        _baseTitle = title;

        ClearSlots();
        if (inventory == null || slotPrefab == null || _grid == null) return;

        float equipW = 0f, equipH = 0f;
        if (equipment != null && equipment.Size > 0)
            BuildEquipmentRow(equipment, slotPrefab, out equipW, out equipH);

        float topInset = _titleHeight + _padding * 0.5f + (equipH > 0f ? equipH + _sectionGap : 0f);
        _viewport.offsetMax = new Vector2(-_padding, -topInset);      // slot không bao giờ đè title / hàng trang bị

        InventoryConfig cfg = inventory.InventoryConfig;
        int cols = cfg != null ? Mathf.Max(1, cfg.NumberOfColumns) : 4;
        int rows = Mathf.Max(1, Mathf.CeilToInt(inventory.Size / (float)cols));
        _grid.constraintCount = cols;

        float contentW = cols * _cellSize.x + (cols - 1) * _spacing.x;
        float contentH = rows * _cellSize.y + (rows - 1) * _spacing.y;
        float width = Mathf.Max(contentW, equipW) + _padding * 2f;
        float fullHeight = contentH + topInset + _padding;
        _rootRect.sizeDelta = new Vector2(width, Mathf.Min(fullHeight, _maxPanelHeight));

        for (int i = 0; i < inventory.Size; i++)
        {
            InventorySlotView slot = Instantiate(slotPrefab, _content);
            slot.Bind(inventory, i);
            _slots.Add(slot);
        }

        LayoutRebuilder.ForceRebuildLayoutImmediate(_content);
        _scroll.verticalNormalizedPosition = 1f;
        RefreshTitle();
    }

    private void BuildEquipmentRow(Inventory equipment, InventorySlotView slotPrefab, out float width, out float height)
    {
        int n = equipment.Size;
        width = n * _cellSize.x + (n - 1) * _spacing.x;
        height = _cellSize.y + _equipmentLabelHeight;

        var rowGo = new GameObject("EquipmentRow", typeof(RectTransform));
        _equipRow = (RectTransform)rowGo.transform;
        _equipRow.SetParent(_background, false);
        _equipRow.anchorMin = _equipRow.anchorMax = new Vector2(0.5f, 1f);
        _equipRow.pivot = new Vector2(0.5f, 1f);
        _equipRow.anchoredPosition = new Vector2(0f, -(_titleHeight + _padding * 0.5f));
        _equipRow.sizeDelta = new Vector2(width, height);

        InventoryConfig cfg = equipment.InventoryConfig;
        Vector2 topLeft = new Vector2(0f, 1f);
        for (int i = 0; i < n; i++)
        {
            float x = i * (_cellSize.x + _spacing.x);

            var labelGo = new GameObject("Label", typeof(RectTransform), typeof(TextMeshProUGUI));
            var lrt = (RectTransform)labelGo.transform;
            lrt.SetParent(_equipRow, false);
            lrt.anchorMin = lrt.anchorMax = lrt.pivot = topLeft;
            lrt.anchoredPosition = new Vector2(x, 0f);
            lrt.sizeDelta = new Vector2(_cellSize.x, _equipmentLabelHeight);
            var tmp = labelGo.GetComponent<TextMeshProUGUI>();
            tmp.text = cfg != null ? cfg.GetSlotLabel(i) : string.Empty;
            tmp.fontSize = _equipmentFontSize;
            tmp.alignment = TextAlignmentOptions.Center;
            tmp.color = new Color(0.8f, 0.8f, 0.8f);
            tmp.raycastTarget = false;

            InventorySlotView slot = Instantiate(slotPrefab, _equipRow);
            var srt = (RectTransform)slot.transform;
            srt.anchorMin = srt.anchorMax = srt.pivot = topLeft;
            srt.anchoredPosition = new Vector2(x, -_equipmentLabelHeight);
            srt.sizeDelta = _cellSize;
            slot.Bind(equipment, i);
            _equipSlots.Add(slot);
        }
    }

    private void ClearSlots()
    {
        for (int i = 0; i < _slots.Count; i++)
            if (_slots[i] != null) Destroy(_slots[i].gameObject);
        _slots.Clear();
        for (int i = 0; i < _equipSlots.Count; i++)
            if (_equipSlots[i] != null) Destroy(_equipSlots[i].gameObject);
        _equipSlots.Clear();
        if (_equipRow != null) { Destroy(_equipRow.gameObject); _equipRow = null; }
    }

    private void HandleInventoryChanged(InventoryChanged e)
    {
        if (e._inventory != _inventory) return;
        RefreshTitle();
    }

    private void RefreshTitle()
    {
        if (_title == null || _inventory == null) return;
        InventoryConfig cfg = _inventory.InventoryConfig;
        if (cfg != null && cfg.IsWeightBased)
            _title.text = $"{_baseTitle}  ({_inventory.GetCurrentWeight():0.0}/{cfg.MaxWeight:0.#} kg)";
        else
            _title.text = _baseTitle;
    }
}
