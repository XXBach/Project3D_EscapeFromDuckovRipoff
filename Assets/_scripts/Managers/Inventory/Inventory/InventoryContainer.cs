using UnityEngine;

/// <summary>Vật chứa tương tác được (Hideout Stash, túi loot). Đi cùng InventoryOwner trên cùng object.</summary>
[RequireComponent(typeof(InventoryOwner))]
public class InventoryContainer : MonoBehaviour, IInteractable
{
    [SerializeField] private string _prompt = "Mở";
    [Tooltip("Tiêu đề panel phải. Để trống = lấy tên trong InventoryConfig")]
    [SerializeField] private string _title;
    [Tooltip("Đi xa hơn khoảng này (m) thì panel phải tự đóng. Nên lớn hơn bán kính của Interactor 1 chút")]
    [SerializeField] private float _maxOpenDistance = 3.5f;
    [Tooltip("Dùng cho túi loot: hết đồ thì tự biến mất (sau khi panel đóng)")]
    [SerializeField] private bool _destroyWhenEmpty;

    private InventoryOwner _owner;
    private bool _checkEmpty;

    public string InteractionPrompt => _prompt;
    public bool CanInteract => _owner != null && _owner.Inventory != null;

    private void Awake() => _owner = GetComponent<InventoryOwner>();

    private void OnEnable() => Bus<InventoryChanged>.OnEvent += HandleInventoryChanged;
    private void OnDisable() => Bus<InventoryChanged>.OnEvent -= HandleInventoryChanged;

    private void HandleInventoryChanged(InventoryChanged e)
    {
        if (_destroyWhenEmpty && _owner != null && e._inventory == _owner.Inventory) _checkEmpty = true;
    }

    private void Update()
    {
        if (!_checkEmpty || _owner == null || _owner.Inventory == null) return;
        if (!_owner.Inventory.IsEmpty()) { _checkEmpty = false; return; }

        // Đợi người chơi đóng panel rồi mới xóa túi
        bool shown = InventoryPanelManager.Instance != null && InventoryPanelManager.Instance.IsInventoryShown(_owner.Inventory);
        if (!shown) Destroy(gameObject);
    }

    public void Interact(GameObject interactor)
    {
        if (!CanInteract) return;
        Bus<OpenExternalInventoryRequest>.Raise(
            new OpenExternalInventoryRequest(_owner.Inventory, _title, transform, _maxOpenDistance));
        Bus<Interacting>.Raise(new Interacting(true));
    }
}
