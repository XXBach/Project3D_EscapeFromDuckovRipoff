using UnityEngine;

/// <summary>Khi enemy xuất hiện: roll LootTable và nhét kết quả vào inventory của enemy.</summary>
[RequireComponent(typeof(InventoryOwner))]
public class EnemyLoot : MonoBehaviour
{
    [SerializeField] private LootTable _lootTable;

    private void Start()
    {
        var owner = GetComponent<InventoryOwner>();
        if (_lootTable == null || owner.Inventory == null) return;

        foreach (ItemInstance item in _lootTable.Roll())
            owner.Inventory.AddItem(item);
    }
}
