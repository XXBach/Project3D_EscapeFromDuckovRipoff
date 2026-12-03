using UnityEngine;

[CreateAssetMenu(fileName = "InventoryData", menuName = "Scriptable Objects/InventoryData")]
public class InventoryData : ScriptableObject
{
    [SerializeField] private int _maxInventorySize = 20;
    [SerializeField] private float _maxInteractionDistance = 3f;
    [SerializeField] private int _itemStackLimit = 99;
}
