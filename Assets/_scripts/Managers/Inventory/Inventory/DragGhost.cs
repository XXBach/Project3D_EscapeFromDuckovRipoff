using UnityEngine;
using UnityEngine.UI;

/// <summary>Icon bám theo con trỏ khi kéo. Được InventoryPanelManager tự tạo lúc runtime.</summary>
public class DragGhost : MonoBehaviour
{
    public static DragGhost Instance { get; private set; }

    private Image _image;
    private RectTransform _rect;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetStatics() => Instance = null;

    public static DragGhost Create(RectTransform canvasRect)
    {
        var go = new GameObject("DragGhost", typeof(RectTransform), typeof(Image));
        go.transform.SetParent(canvasRect, false);
        var rt = (RectTransform)go.transform;
        rt.anchorMin = rt.anchorMax = rt.pivot = new Vector2(0.5f, 0.5f);
        rt.sizeDelta = new Vector2(70f, 70f);

        var img = go.GetComponent<Image>();
        img.raycastTarget = false;
        img.preserveAspect = true;

        var ghost = go.AddComponent<DragGhost>();
        ghost._image = img;
        ghost._rect = rt;
        Instance = ghost;
        go.SetActive(false);
        return ghost;
    }

    public void Show(Sprite sprite)
    {
        _image.sprite = sprite;
        _image.color = new Color(1f, 1f, 1f, 0.85f);
        gameObject.SetActive(true);
        transform.SetAsLastSibling();            // luôn nằm trên cùng
    }

    public void Move(Vector2 screenPosition) => _rect.position = screenPosition;   // Canvas Overlay: position = pixel màn hình

    public void Hide() => gameObject.SetActive(false);
}
