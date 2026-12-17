using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// Checkpoint duy nhất ghi save inventory: đi từ Hideout ra combat (đồ mang theo)
/// và từ combat về Base (chiến lợi phẩm). Thoát game giữa chừng thì KHÔNG ghi gì cả.
/// </summary>
public static class GameSceneLoader
{
    public static void SaveCheckpoint()
    {
        EquipmentController equipment = UnityEngine.Object.FindAnyObjectByType<EquipmentController>();
        if (equipment != null) equipment.ReturnMagazinesToBackpack();   // đạn trong băng về balo TRƯỚC khi ghi
        InventoryOwner.SaveAll();
    }

    public static void Travel(string sceneName)
    {
        SaveCheckpoint();
        SceneManager.LoadScene(sceneName);
    }
}