using UnityEngine;

public static class ItemVisuals
{
    public static Color GetRarityColor(Rarity rarity)
    {
        switch (rarity)
        {
            case Rarity.Normal: return new Color(0.30f, 0.85f, 0.35f);
            case Rarity.Rare: return new Color(1.00f, 0.90f, 0.20f);
            case Rarity.SuperRare: return new Color(1.00f, 0.55f, 0.10f);   // Color.orange không tồn tại trong Unity
            case Rarity.EndGame: return new Color(0.95f, 0.25f, 0.25f);
            default: return Color.white;
        }
    }

    public static string GetRarityName(Rarity rarity)
    {
        switch (rarity)
        {
            case Rarity.Normal: return "Thường";
            case Rarity.Rare: return "Hiếm";
            case Rarity.SuperRare: return "Siêu hiếm";
            case Rarity.EndGame: return "Cuối game";
            default: return rarity.ToString();
        }
    }
}
