using UnityEngine;

/// <summary>Con trỏ hệ thống: ẩn khi chơi (dùng crosshair), hiện khi mở inventory.</summary>
public class CrosshairCursor : MonoBehaviour
{
    [SerializeField] private RectTransform _crosshair;
    [SerializeField] private Canvas _canvas;

    private void Start() => SetGameplayCursor(true);

    private void OnEnable() => Bus<InventoryStateChanged>.OnEvent += HandleInventoryState;
    private void OnDisable() => Bus<InventoryStateChanged>.OnEvent -= HandleInventoryState;

    private void HandleInventoryState(InventoryStateChanged e) => SetGameplayCursor(!e._isOpen);

    private void SetGameplayCursor(bool gameplay)
    {
        Cursor.visible = !gameplay;                  // mở inventory: hiện chuột hệ thống
        Cursor.lockState = CursorLockMode.Confined;  // vẫn nhốt trong Game window
    }
}
