using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "ItemDatabase", menuName = "Scriptable Objects/ItemDatabase")]
public class ItemDatabase : ScriptableObject
{
    [SerializeField] private List<ItemIdentifier> _items = new List<ItemIdentifier>();

    private Dictionary<int, ItemIdentifier> _lookup;

    private void OnEnable() => BuildLookup();

#if UNITY_EDITOR
    private void OnValidate()
    {
        BuildLookup();
        CheckDuplicates();
    }
#endif

    private void BuildLookup()
    {
        _lookup = new Dictionary<int, ItemIdentifier>(_items.Count);
        foreach (var item in _items)
        {
            if (item == null || item.ItemID == 0) continue;
            _lookup[item.ItemID] = item;   // Id trùng thì cái sau đè, CheckDuplicates sẽ báo
        }
    }

    public ItemIdentifier GetById(int id)
    {
        if (_lookup == null) BuildLookup();   // phòng trường hợp chưa build
        return _lookup.TryGetValue(id, out var def) ? def : null;
    }

    public bool TryGetById(int id, out ItemIdentifier def)
    {
        if (_lookup == null) BuildLookup();
        return _lookup.TryGetValue(id, out def);
    }

#if UNITY_EDITOR
    private void CheckDuplicates()
    {
        var seen = new HashSet<int>();
        foreach (var item in _items)
        {
            if (item == null) continue;
            if (!seen.Add(item.ItemID))
                Debug.LogError($"ItemDatabase: Id trùng \"{item.ItemID}\" ({item.name})", this);
        }
    }
#endif
}