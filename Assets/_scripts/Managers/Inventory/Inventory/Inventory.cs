using UnityEngine;

abstract class Inventory 
{
    private int _width = 20;
    private int _height = 20;
    private int _cellSize = 1;
    // Inventory không phải MonoBehaviour nên [SerializeField] ở đây không có tác dụng (đã bỏ).
    // Khi cần font cho debug, hãy truyền từ class MonoBehaviour bên ngoài vào.
    private Font _font;
    public Grid<InventoryNode> _inventoryGrid;

    public virtual void GridSetup()
    {
        _inventoryGrid = new Grid<InventoryNode>(_width, _height, _cellSize, _font, Vector3.zero, (Grid<InventoryNode> g, int x, int y) => CreateInventoryNode(g, x, y));
    }
    //AddItem chia ra co vi tri va khong co vi tri
    public virtual void AddItem(Grid<InventoryNode> _grid, int XCoordinate, int YCoordinate, Item storedItem)
    {
        InventoryNode _wantsToStore = _grid.GetGridObject(XCoordinate, YCoordinate);
        if (_wantsToStore == null)
        {
            Debug.Log("Position is out of the inventory grid");   // SỬA: ô nằm ngoài lưới trả về null -> trước đây gây NullReferenceException
            return;
        }
        if(_wantsToStore.StoredItem == null)
        {
            _grid.SetGridObject(XCoordinate, YCoordinate, new InventoryNode(new Vector2Int(XCoordinate, YCoordinate), storedItem, _grid));
            _grid.TriggerGridObjectChanged(XCoordinate, YCoordinate);
        }
        else
        {
            Debug.Log("Another Item is already in place");
        }
    }
    public virtual void AddItem(Grid<InventoryNode> _grid, Item storedItem)
    {
        foreach(InventoryNode node in _grid.GridArray)
        {
            if (node.StoredItem == null)
            {
                _grid.SetGridObject(node.ItemCoordinates.x, node.ItemCoordinates.y, new InventoryNode(new Vector2Int(node.ItemCoordinates.x, node.ItemCoordinates.y), storedItem, _grid));
                _grid.TriggerGridObjectChanged(node.ItemCoordinates.x, node.ItemCoordinates.y);
                return;   // SỬA: code cũ không dừng nên nhét cùng 1 item vào TẤT CẢ các ô trống
            }
        }
        Debug.Log("Inventory is full");
    }
    public virtual InventoryNode CreateInventoryNode(Grid<InventoryNode> _grid, int XCoordinate, int YCoordinate)
    {
        // SỬA: dùng _grid được truyền vào. _inventoryGrid vẫn còn null vì lưới đang trong quá trình được tạo.
        InventoryNode newNode = new InventoryNode(new Vector2Int(XCoordinate, YCoordinate), _grid);
        return newNode;
    }
}
