using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>Đọc phím ToggleInventory (Tab). Gắn lên Player cùng PlayerInput.</summary>
[RequireComponent(typeof(PlayerInput))]
public class PlayerInventoryInput : MonoBehaviour
{
    private PlayerInput _playerInput;

    private void Awake() => _playerInput = GetComponent<PlayerInput>();

    private void Update()
    {
        if (InputUtility.WasPressed(_playerInput, "ToggleInventory", Key.Tab))
            Bus<ToggleInventoryRequest>.Raise();
    }
}

public static class InputUtility
{
    /// <summary>Dùng action trong Input Actions nếu đã tạo, không thì dùng phím dự phòng.</summary>
    public static bool WasPressed(PlayerInput playerInput, string actionName, Key fallbackKey)
    {
        if (playerInput != null && playerInput.actions != null)
        {
            InputAction action = playerInput.actions.FindAction(actionName, false);
            if (action != null) return action.WasPressedThisFrame();
        }
        Keyboard kb = Keyboard.current;
        return kb != null && kb[fallbackKey].wasPressedThisFrame;
    }
}
