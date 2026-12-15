using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

/// <summary>Khung mô tả item khi rê chuột. Được InventoryPanelManager tự tạo lúc runtime.</summary>
public class InventoryTooltip : MonoBehaviour
{
    public static InventoryTooltip Instance { get; private set; }

    private RectTransform _rect;
    private TextMeshProUGUI _text;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetStatics() => Instance = null;

    public static InventoryTooltip Create(RectTransform canvasRect)
    {
        var go = new GameObject("InventoryTooltip", typeof(RectTransform), typeof(Image), typeof(VerticalLayoutGroup), typeof(ContentSizeFitter));
        go.transform.SetParent(canvasRect, false);

        var rt = (RectTransform)go.transform;
        rt.sizeDelta = new Vector2(280f, 0f);

        var bg = go.GetComponent<Image>();
        bg.color = new Color(0f, 0f, 0f, 0.92f);
        bg.raycastTarget = false;

        var vlg = go.GetComponent<VerticalLayoutGroup>();
        vlg.padding = new RectOffset(10, 10, 8, 8);
        vlg.childControlWidth = true;
        vlg.childControlHeight = true;
        vlg.childForceExpandWidth = true;
        vlg.childForceExpandHeight = false;

        var fitter = go.GetComponent<ContentSizeFitter>();
        fitter.horizontalFit = ContentSizeFitter.FitMode.Unconstrained;
        fitter.verticalFit = ContentSizeFitter.FitMode.PreferredSize;

        var textGo = new GameObject("Text", typeof(RectTransform), typeof(TextMeshProUGUI));
        textGo.transform.SetParent(go.transform, false);
        var tmp = textGo.GetComponent<TextMeshProUGUI>();
        tmp.fontSize = 18f;
        tmp.color = Color.white;
        tmp.richText = true;
        tmp.raycastTarget = false;

        var tip = go.AddComponent<InventoryTooltip>();
        tip._rect = rt;
        tip._text = tmp;
        Instance = tip;
        go.SetActive(false);
        return tip;
    }

    public void Show(ItemInstance item)
    {
        if (item == null || item.Definition == null) { Hide(); return; }
        ItemIdentifier def = item.Definition;
        string color = ColorUtility.ToHtmlStringRGB(ItemVisuals.GetRarityColor(def.ItemRarity));

        string extra = def.GetStatsDescription();
        string extraLine = string.IsNullOrEmpty(extra) ? string.Empty : $"<color=#8FD3FF>{extra}</color>\n";

        _text.text =
            $"<b><color=#{color}>{def.ItemName}</color></b>\n" +
            $"<size=80%><color=#{color}>{ItemVisuals.GetRarityName(def.ItemRarity)}</color></size>\n" +
            $"{def.ItemDescription}\n" +
            extraLine +
            $"<size=80%><color=#BBBBBB>Cân nặng: {def.ItemWeight:0.##} kg  |  Giá trị: {def.ItemValue}</color></size>";

        gameObject.SetActive(true);
        transform.SetAsLastSibling();
        LayoutRebuilder.ForceRebuildLayoutImmediate(_rect);
        Follow();
    }

    public void Hide() => gameObject.SetActive(false);

    private void Update() => Follow();

    private void Follow()
    {
        if (Mouse.current == null) return;
        Vector2 mouse = Mouse.current.position.ReadValue();
        bool right = mouse.x > Screen.width * 0.6f;
        bool bottom = mouse.y < Screen.height * 0.3f;
        _rect.pivot = new Vector2(right ? 1f : 0f, bottom ? 0f : 1f);
        _rect.position = mouse + new Vector2(right ? -16f : 16f, bottom ? 16f : -16f);
    }
}
