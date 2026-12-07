using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
public class InventorySlotView : MonoBehaviour
{
    [Header("Original Prefabs")]
    [SerializeField] private Image _itemBackground;
    [SerializeField] private Image _itemIcon;
    [SerializeField] private TextMeshProUGUI _itemQuantityText;

    [Header("Runtime Data")]
    private ItemInstance _itemInThisSlot;
    private Inventory _belongInventory;
    private int _slotIndex;
    private void OnEnable()
    {
        if (_belongInventory != null)
        {
            Bus<InventoryChanged>.OnEvent += UpdateSlotView;
        }
    }
    private void OnDisable()
    {
        if (_belongInventory != null)
        {
            Bus<InventoryChanged>.OnEvent -= UpdateSlotView;
        }
    }
    public void SetSlotView(Inventory belongInventory, int slotIndex)
    {
        _belongInventory = belongInventory;
        _slotIndex = slotIndex;
        UpdateSlotView(new InventoryChanged(_belongInventory, slotIndex));
    }
    public void UpdateSlotView(InventoryChanged inventoryChanged)
    {
        if (inventoryChanged._inventory != _belongInventory || inventoryChanged._slotIndex != _slotIndex) return;
        _itemInThisSlot = _belongInventory.GetItems()[_slotIndex];
        if (_itemInThisSlot == null)
        {
            _itemBackground.enabled = false;
            _itemIcon.enabled = false;
            _itemQuantityText.enabled = false;
        }
        else
        {
            _itemBackground.enabled = true;
            _itemIcon.enabled = true;
            _itemQuantityText.enabled = true;
            _itemIcon.sprite = _itemInThisSlot.ItemInstanceData._itemIdentifier.ItemIcon;
            _itemQuantityText.text = _itemInThisSlot.ItemInstanceData._currentStack.ToString();
            switch(_itemInThisSlot.ItemInstanceData._itemIdentifier.ItemRarity)
            {
                case Rarity.Normal:
                    _itemBackground.color = Color.green;
                    break;
                case Rarity.Rare:
                    _itemBackground.color = Color.yellow;
                    break;
                case Rarity.SuperRare:
                    _itemBackground.color = Color.orange;
                    break;
                case Rarity.EndGame:
                    _itemBackground.color = Color.red;
                    break;
                default:
                    _itemBackground.color = Color.white;
                    break;
            }
        }
    }
}
