using UnityEngine;

/// <summary>
/// Khi enemy chết: sinh túi loot tại chỗ, chuyển Inventory của enemy sang túi (cùng instance), rồi hủy enemy.
/// Cần bỏ lệnh Destroy trong CharacterDataManager (bản CharacterDataManager đi kèm đã xử lý).
/// </summary>
public class EnemyDeathHandler : MonoBehaviour
{
    [SerializeField] private CharacterDataManager _character;
    [SerializeField] private InventoryOwner _inventoryOwner;
    [SerializeField] private GameObject _lootContainerPrefab;
    [Tooltip("Enemy có tâm ở độ cao này so với mặt đất, túi loot sẽ được đặt thấp hơn tâm enemy chừng đó")]
    [SerializeField] private float _groundOffset = 0.9f;

    private bool _handled;

    private void Awake()
    {
        if (_character == null) _character = GetComponent<CharacterDataManager>();
        if (_inventoryOwner == null) _inventoryOwner = GetComponent<InventoryOwner>();
    }

    private void OnEnable() => Bus<CharacterDied>.OnEvent += HandleCharacterDied;
    private void OnDisable() => Bus<CharacterDied>.OnEvent -= HandleCharacterDied;

    private void HandleCharacterDied(CharacterDied e)
    {
        if (_handled || e._character != _character) return;     // chỉ xử lý đúng enemy này
        _handled = true;

        Inventory inv = _inventoryOwner != null ? _inventoryOwner.Inventory : null;
        if (_lootContainerPrefab != null && inv != null && !inv.IsEmpty())
        {
            Vector3 pos = transform.position + Vector3.down * _groundOffset;
            GameObject bag = Instantiate(_lootContainerPrefab, pos, Quaternion.identity);
            var bagOwner = bag.GetComponent<InventoryOwner>();
            if (bagOwner != null) bagOwner.SetInventory(inv);
        }
        Destroy(gameObject);
    }
}
