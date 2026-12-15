using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.UI;

/// <summary>
/// Một ô trên UI. Vẽ icon/số lượng/viền độ hiếm và xử lý kéo thả, chuyển nhanh (chuột phải), tooltip.
/// UI chỉ gửi yêu cầu cho InventoryTransferService, không tự sửa dữ liệu.
/// </summary>
public class InventorySlotView : MonoBehaviour,
    IBeginDragHandler, IDragHandler, IEndDragHandler, IDropHandler,
    IPointerClickHandler, IPointerEnterHandler, IPointerExitHandler
{
    [Header("Original Prefabs")]
    [SerializeField] private Image _itemBackground;
    [SerializeField] private Image _itemIcon;
    [SerializeField] private TextMeshProUGUI _itemQuantityText;

    private Inventory _belongInventory;
    private int _slotIndex;
    private bool _ready;

    // Trạng thái kéo dùng chung cho mọi slot (chỉ có 1 lần kéo tại 1 thời điểm)
    private static InventorySlotView _dragSource;
    private static int _dragAmount;

    private void Awake()
    {
        if (_itemBackground == null || _itemIcon == null || _itemQuantityText == null)
        {
            Debug.LogError("InventorySlotView: thiếu tham chiếu Image/Text trên prefab slot", this);
            return;
        }

        // Nền ô: root phải có 1 Graphic bật Raycast Target thì mới nhận kéo thả
        Image hit = GetComponent<Image>();
        if (hit == null) hit = gameObject.AddComponent<Image>();
        hit.color = new Color(0f, 0f, 0f, 0.45f);
        hit.raycastTarget = true;

        Stretch(_itemBackground.rectTransform, 0f);
        Stretch(_itemIcon.rectTransform, 6f);
        _itemBackground.raycastTarget = false;     // chỉ nền ô nhận raycast
        _itemIcon.raycastTarget = false;
        _itemIcon.preserveAspect = true;

        RectTransform t = _itemQuantityText.rectTransform;
        t.anchorMin = t.anchorMax = t.pivot = new Vector2(1f, 0f);
        t.anchoredPosition = new Vector2(-4f, 2f);
        t.sizeDelta = new Vector2(70f, 26f);
        _itemQuantityText.fontSize = 18f;
        _itemQuantityText.alignment = TextAlignmentOptions.BottomRight;
        _itemQuantityText.raycastTarget = false;

        _ready = true;
    }

    private static void Stretch(RectTransform rt, float inset)
    {
        rt.anchorMin = Vector2.zero;
        rt.anchorMax = Vector2.one;
        rt.offsetMin = new Vector2(inset, inset);
        rt.offsetMax = new Vector2(-inset, -inset);
    }

    // Đăng ký LUÔN ở OnEnable (bản cũ chỉ đăng ký khi đã có inventory nên slot vừa Instantiate không bao giờ nhận event)
    private void OnEnable() => Bus<InventoryChanged>.OnEvent += HandleInventoryChanged;

    private void OnDisable()
    {
        Bus<InventoryChanged>.OnEvent -= HandleInventoryChanged;
        if (_dragSource == this)
        {
            _dragSource = null;
            if (DragGhost.Instance != null) DragGhost.Instance.Hide();
        }
    }

    public void Bind(Inventory inventory, int slotIndex)
    {
        _belongInventory = inventory;
        _slotIndex = slotIndex;
        Refresh();
    }

    private void HandleInventoryChanged(InventoryChanged e)
    {
        if (_belongInventory == null || e._inventory != _belongInventory || e._slotIndex != _slotIndex) return;
        Refresh();
    }

    public void Refresh()
    {
        if (!_ready || _belongInventory == null) return;

        ItemInstance item = _belongInventory.GetItemAt(_slotIndex);
        bool has = item != null && item.Definition != null;

        _itemBackground.enabled = has;
        _itemIcon.enabled = has;
        _itemQuantityText.enabled = has && item.Stack > 1;
        if (!has) return;

        _itemIcon.sprite = item.Definition.ItemIcon;
        _itemIcon.color = Color.white;
        _itemQuantityText.text = item.Stack.ToString();

        Color c = ItemVisuals.GetRarityColor(item.Definition.ItemRarity);
        c.a = 0.45f;
        _itemBackground.color = c;
    }

    // ------------------------------------------------------------------ Kéo thả
    public void OnBeginDrag(PointerEventData eventData)
    {
        if (!_ready || eventData.button != PointerEventData.InputButton.Left) return;
        ItemInstance item = _belongInventory != null ? _belongInventory.GetItemAt(_slotIndex) : null;
        if (item == null) return;

        _dragSource = this;
        _dragAmount = item.Stack;

        // Giữ Shift khi bắt đầu kéo: chỉ lấy một nửa
        Keyboard kb = Keyboard.current;
        bool split = kb != null && (kb.leftShiftKey.isPressed || kb.rightShiftKey.isPressed);
        if (split && item.Stack > 1) _dragAmount = item.Stack / 2;

        if (InventoryTooltip.Instance != null) InventoryTooltip.Instance.Hide();
        if (DragGhost.Instance != null)
        {
            DragGhost.Instance.Show(item.Definition.ItemIcon);
            DragGhost.Instance.Move(eventData.position);
        }
        _itemIcon.color = new Color(1f, 1f, 1f, 0.35f);   // làm mờ ô nguồn
    }

    public void OnDrag(PointerEventData eventData)
    {
        if (_dragSource != this) return;
        if (DragGhost.Instance != null) DragGhost.Instance.Move(eventData.position);
    }

    public void OnDrop(PointerEventData eventData)
    {
        if (_dragSource == null || _belongInventory == null) return;
        InventoryTransferService.TransferItem(
            _dragSource._belongInventory, _dragSource._slotIndex,
            _belongInventory, _slotIndex, _dragAmount);
    }

    public void OnEndDrag(PointerEventData eventData)
    {
        if (_dragSource != this) return;
        _dragSource = null;
        if (DragGhost.Instance != null) DragGhost.Instance.Hide();
        Refresh();      // luôn bỏ làm mờ, thành công hay không
    }

    // ------------------------------------------------------------------ Chuyển nhanh (chuột phải)
    public void OnPointerClick(PointerEventData eventData)
    {
        if (eventData.button != PointerEventData.InputButton.Right || _belongInventory == null) return;
        if (InventoryPanelManager.Instance == null) return;

        // Ưu tiên panel phải (stash/xác). Không có thì thử dùng consumable, rồi mới tới lắp/tháo trang bị
        Inventory other = InventoryPanelManager.Instance.GetOtherInventory(_belongInventory);
        if (other == null && TryUseConsumable()) return;
        if (other == null) other = InventoryPanelManager.Instance.GetEquipmentCounterpart(_belongInventory);
        if (other == null) return;

        if (InventoryTooltip.Instance != null) InventoryTooltip.Instance.Hide();
        InventoryTransferService.QuickTransfer(_belongInventory, _slotIndex, other);
    }
    /// <returns>true nếu ô này là consumable trong balo người chơi (đã xử lý, dù dùng được hay không).</returns>
    private bool TryUseConsumable()
    {
        InventoryOwner backpack = InventoryOwner.PlayerBackpack;
        if (backpack == null || _belongInventory != backpack.Inventory) return false;

        ItemInstance item = _belongInventory.GetItemAt(_slotIndex);
        if (item == null || !(item.Definition is ConsumableStats consumable)) return false;

        if (consumable.Use(backpack.Character))
        {
            item.SetStack(item.Stack - 1);
            if (item.Stack <= 0) _belongInventory.SetSlot(_slotIndex, null);
            else _belongInventory.NotifyChanged(_slotIndex);
            if (InventoryTooltip.Instance != null) InventoryTooltip.Instance.Hide();
        }
        return true;
    }
    // ------------------------------------------------------------------ Tooltip
    public void OnPointerEnter(PointerEventData eventData)
    {
        if (_dragSource != null || _belongInventory == null || InventoryTooltip.Instance == null) return;
        ItemInstance item = _belongInventory.GetItemAt(_slotIndex);
        if (item != null) InventoryTooltip.Instance.Show(item);
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        if (InventoryTooltip.Instance != null) InventoryTooltip.Instance.Hide();
    }
}
