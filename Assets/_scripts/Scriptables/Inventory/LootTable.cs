using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "LootTable", menuName = "Scriptable Objects/LootTable")]
public class LootTable : ScriptableObject
{
    [System.Serializable]
    public class LootEntry
    {
        public ItemIdentifier _item;
        [Min(0f)] public float _weight = 1f;
        [Min(1)] public int _minAmount = 1;
        [Min(1)] public int _maxAmount = 1;
    }

    [SerializeField, Min(0)] private int _minRolls = 1;
    [SerializeField, Min(0)] private int _maxRolls = 3;
    [Tooltip("Tắt: mỗi dòng chỉ được trúng tối đa 1 lần trong 1 lần roll")]
    [SerializeField] private bool _allowDuplicateEntries = false;
    [SerializeField] private List<LootEntry> _entries = new List<LootEntry>();

    public List<ItemInstance> Roll()
    {
        var result = new List<ItemInstance>();
        if (_entries == null || _entries.Count == 0) return result;

        int rolls = Random.Range(_minRolls, Mathf.Max(_minRolls, _maxRolls) + 1);
        var pool = new List<LootEntry>(_entries);

        for (int r = 0; r < rolls && pool.Count > 0; r++)
        {
            LootEntry entry = PickWeighted(pool);
            if (entry == null) break;
            if (!_allowDuplicateEntries) pool.Remove(entry);

            int amount = Random.Range(entry._minAmount, Mathf.Max(entry._minAmount, entry._maxAmount) + 1);
            if (amount > 0) result.Add(new ItemInstance(entry._item, amount, 1f));
        }
        return result;
    }

    private static LootEntry PickWeighted(List<LootEntry> pool)
    {
        float total = 0f;
        for (int i = 0; i < pool.Count; i++)
            if (pool[i]._item != null && pool[i]._weight > 0f) total += pool[i]._weight;
        if (total <= 0f) return null;

        float roll = Random.value * total;
        for (int i = 0; i < pool.Count; i++)
        {
            if (pool[i]._item == null || pool[i]._weight <= 0f) continue;
            roll -= pool[i]._weight;
            if (roll <= 0f) return pool[i];
        }
        return null;
    }

    [ContextMenu("Test Roll x1000 (xem Console)")]
    private void TestRoll()
    {
        var counts = new Dictionary<string, int>();
        for (int i = 0; i < 1000; i++)
            foreach (ItemInstance it in Roll())
            {
                string n = it.Definition.ItemName;
                counts[n] = counts.TryGetValue(n, out int c) ? c + it.Stack : it.Stack;
            }
        foreach (var kv in counts) Debug.Log($"[LootTable:{name}] {kv.Key}: {kv.Value} (tổng trong 1000 lần roll)");
    }
}
