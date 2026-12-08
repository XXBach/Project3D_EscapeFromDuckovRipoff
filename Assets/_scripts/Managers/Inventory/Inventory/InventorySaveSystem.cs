using System.Collections.Generic;
using System.IO;
using UnityEngine;

[System.Serializable]
public class SlotSaveData
{
    public int slot;
    public int itemId;
    public int stack;
    public float durability;
}

[System.Serializable]
public class InventorySaveData
{
    public List<SlotSaveData> slots = new List<SlotSaveData>();
}

/// <summary>Lưu/tải Inventory ra JSON trong Application.persistentDataPath. Chỉ lưu các ô có item.</summary>
public static class InventorySaveSystem
{
    private static string GetPath(string id) => Path.Combine(Application.persistentDataPath, $"inventory_{id}.json");

    public static void Save(string id, Inventory inventory)
    {
        if (string.IsNullOrEmpty(id) || inventory == null) return;

        var data = new InventorySaveData();
        for (int i = 0; i < inventory.Size; i++)
        {
            ItemInstance item = inventory.GetItemAt(i);
            if (item == null || item.Definition == null) continue;
            data.slots.Add(new SlotSaveData
            {
                slot = i,
                itemId = item.Definition.ItemID,
                stack = item.Stack,
                durability = item.Durability
            });
        }

        try { File.WriteAllText(GetPath(id), JsonUtility.ToJson(data, true)); }
        catch (System.Exception e) { Debug.LogError($"InventorySaveSystem: lưu '{id}' thất bại: {e.Message}"); }
    }

    /// <returns>true nếu có file lưu và đã tải (kể cả khi inventory lưu là rỗng).</returns>
    public static bool TryLoad(string id, Inventory inventory, ItemDatabase database)
    {
        if (string.IsNullOrEmpty(id) || inventory == null) return false;
        string path = GetPath(id);
        if (!File.Exists(path)) return false;

        if (database == null)
        {
            Debug.LogWarning($"InventorySaveSystem: chưa gán ItemDatabase nên không tải được '{id}'");
            return false;
        }

        InventorySaveData data;
        try { data = JsonUtility.FromJson<InventorySaveData>(File.ReadAllText(path)); }
        catch (System.Exception e) { Debug.LogError($"InventorySaveSystem: đọc '{id}' thất bại: {e.Message}"); return false; }
        if (data == null || data.slots == null) return false;

        foreach (SlotSaveData s in data.slots)
        {
            if (!inventory.IsValidIndex(s.slot)) continue;
            if (!database.TryGetById(s.itemId, out ItemIdentifier def))
            {
                Debug.LogWarning($"InventorySaveSystem: không tìm thấy item Id={s.itemId} trong ItemDatabase, bỏ qua");
                continue;
            }
            inventory.SetSlot(s.slot, new ItemInstance(def, Mathf.Max(1, s.stack), s.durability));
        }
        return true;
    }

    public static void Delete(string id)
    {
        string path = GetPath(id);
        if (File.Exists(path)) File.Delete(path);
    }
}
