using UnityEngine;
using UnityEngine.UI;
using TMPro;
using Unity.VisualScripting;
public class InventoryPanelView : MonoBehaviour
{
    [Header("Original Prefabs")]
    [SerializeField] private Image _inventoryPanel;
    [SerializeField] private GridLayoutGroup _inventoryPanelGLG;
    [SerializeField] private TextMeshProUGUI _inventoryTitle;
    
    [Header("Runtime Data")]
    [SerializeField] private Inventory _belongInventory;
    [SerializeField] private InventorySlotView _inventorySlotViewPrefab;

    private InventorySlotView[] _inventorySlots;
    private void Awake()
    {
        _inventorySlots = new InventorySlotView[_belongInventory.InventoryConfig.InventorySize];
        _inventoryPanelGLG.constraintCount = _belongInventory.InventoryConfig.NumberOfColumns;
        for (int i = 0; i < _belongInventory.InventoryConfig.InventorySize; i++)
        {
            InventorySlotView slotView = Instantiate(_inventorySlotViewPrefab, _inventoryPanel.transform);
            slotView.SetSlotView(_belongInventory, i);
            _inventorySlots[i] = slotView;
        }
    }

}
