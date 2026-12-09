using UnityEngine;

public static class DamageCalculator
{
    // Bảng đổi Armor Penetration Level (int) -> xuyên giáp %. Phần tử i = level i. Level vượt bảng thì lấy phần tử cuối.
    // Chỉnh số ở đây để cân bằng (SMG ~ level 6 = 60%, Rifle ~ level 2-3 = 20-30%).
    private static readonly float[] PenPercentByLevel = { 0f, 0.10f, 0.20f, 0.30f, 0.40f, 0.50f, 0.60f };
    private static readonly float[] PenFlatByLevel = { 0f, 2f, 4f, 6f, 8f, 10f, 12f };

    /// <summary>Thang giáp liên tục kiểu LoL: 100 / (100 + giáp hiệu dụng).</summary>
    public static float ArmorMultiplier(float armor, float penPercent, float penFlat)
    {
        float eff = Mathf.Max(0f, armor * (1f - Mathf.Clamp01(penPercent)) - penFlat);
        return 100f / (100f + eff);
    }

    /// <summary>Đổi Armor Penetration Level sang (xuyên giáp %, xuyên giáp cố định).</summary>
    public static void GetArmorPen(int level, out float percent, out float flat)
    {
        int i = Mathf.Clamp(level, 0, PenPercentByLevel.Length - 1);
        percent = PenPercentByLevel[i];
        flat = PenFlatByLevel[i];
    }
}
