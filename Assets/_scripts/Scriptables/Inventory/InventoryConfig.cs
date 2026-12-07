using UnityEngine;

[CreateAssetMenu(fileName = "InventoryConfig", menuName = "Scriptable Objects/InventoryConfig")]
public class InventoryConfig : ScriptableObject
{
    [Header("Inventory Config")]
    [SerializeField] private string _inventoryName;
    [SerializeField] private int _inventorySize;
    [SerializeField] private int _numberOfColumns;
    [SerializeField] private bool _isWeightBased;
    [SerializeField] private float _maxWeight;

    public string InventoryName => _inventoryName;
    public int InventorySize => _inventorySize;
    public int NumberOfColumns => _numberOfColumns;
    public bool IsWeightBased => _isWeightBased;
    public float MaxWeight => _maxWeight;

}
