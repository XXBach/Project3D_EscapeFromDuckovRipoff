using UnityEngine;
public enum Rarity
{
    Normal = 0,
    Rare = 1,
    SuperRare = 2,
    EndGame = 3
}
public enum Category
{
    None = 0,
    Weapon = 1,
    Ammo = 2,
    Equipment = 3,
    Consumable = 4,
    QuestItem = 5
}
[CreateAssetMenu(fileName = "ItemIdentifier", menuName = "Scriptable Objects/ItemIdentifier")]
public class ItemIdentifier : ScriptableObject
{
    [Header("Item Identification")]
    [SerializeField] private int _itemID;
    [SerializeField] private int _itemValue;
    [SerializeField] private int _maxStackSize;
    [SerializeField] private bool _isStackable;
    [SerializeField] private string _itemName;
    [SerializeField] private string _itemDescription;
    [SerializeField] private float _itemWeight;
    [SerializeField] private Category _itemCategory;
    [SerializeField] private Sprite _itemIcon;
    [SerializeField] private Rarity _itemRarity;

    public int ItemID => _itemID;
    public int ItemValue => _itemValue;
    public int MaxStackSize => _maxStackSize;
    public bool IsStackable => _isStackable;
    public string ItemName => _itemName;
    public string ItemDescription => _itemDescription;
    public float ItemWeight => _itemWeight;
    public Category ItemCategory => _itemCategory;
    public Sprite ItemIcon => _itemIcon;
    public Rarity ItemRarity => _itemRarity;
    /// <summary>Mô tả chỉ số riêng của từng loại item (tooltip dùng). Mặc định rỗng.</summary>
    public virtual string GetStatsDescription() => string.Empty;
}
