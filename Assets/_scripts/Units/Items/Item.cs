using UnityEngine;

public enum Rarity
{
    Normal = 0,
    Rare = 1,
    SuperRare = 2,
    EndGame = 3
}
public enum TypeOfItem
{
    None = 0,
    Weapon = 1,
    Equipment = 2,
    Consumable = 3,
    QuestItem = 4
}
[System.Serializable]
public class Item
{
    public string Name { get; private set; }
    public Rarity Scarcity { get; private set; }
    public TypeOfItem ItemType { get; private set; }
    public Domain OwnerDomain { get; private set; }
    
    public Item()
    {
        Name = string.Empty;
        Scarcity = Rarity.Normal;
        ItemType = TypeOfItem.None;
        OwnerDomain = Domain.None;
    }

    public Item(string name, Rarity scarcity, TypeOfItem itemType, Domain ownerDomain)
    {
        Name = name;
        Scarcity = scarcity;
        ItemType = itemType;
        OwnerDomain = ownerDomain;
    }
    public Item(string name, Rarity scarcity, TypeOfItem itemType)
    {
        Name = name;
        Scarcity = scarcity;
        ItemType = itemType;    
        OwnerDomain = Domain.None;
    }
    public Item(string name, Domain ownerDomain)
    {
        Name = name;
        Scarcity = Rarity.Normal;
        ItemType = TypeOfItem.None;
        OwnerDomain = ownerDomain;
    }
    public Item(Rarity scarcity, Domain ownerDomain)
    {
        Name = string.Empty;
        Scarcity = scarcity;
        ItemType = TypeOfItem.None;
        OwnerDomain = ownerDomain;
    }
    public Item(string name)
    {
        Name = name;
    }
    public Item(Domain ownerDomain)
    {
        OwnerDomain = ownerDomain;
    }
    public Item(Rarity scarcity)
    {
        Scarcity = scarcity;
    }
    public Item(Item copyItem)
    {
        Name = copyItem.Name;
        Scarcity = copyItem.Scarcity;
        OwnerDomain = copyItem.OwnerDomain;
        ItemType = copyItem.ItemType;
    }
}
