using System;
using UnityEngine;

[Flags]
public enum Cheat
{
    None = 0,
    AlwaysHeadshot = 1 << 0,   // mọi viên trúng người đều tính headshot (crit)
    AutoAimHead = 1 << 1,      // aimbot: tự ngắm vào đầu địch gần nhất trong tầm
    NoSpread = 1 << 2,         // đạn đi thẳng, không lệch
    NoRecoil = 1 << 3,         // không giật
    InfiniteAmmo = 1 << 4,     // không tốn đạn
    AlwaysMeleeCrit = 1 << 5,  // mọi đòn cận chiến đều crit
    OneHitKill = 1 << 6        // gun & melee đều gây sát thương cực lớn
}

public static class CheatFlags
{
    public const float OneHitKillDamage = 99999f;

    public static bool MasterEnabled { get; set; }
    private static Cheat _active = Cheat.None;

    // Tắt Domain Reload thì static không tự reset, nên reset tay khi vào Play
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetOnLoad()
    {
        MasterEnabled = false;
        _active = Cheat.None;
    }

    public static bool Has(Cheat cheat) => MasterEnabled && (_active & cheat) != 0;
    public static bool IsToggledOn(Cheat cheat) => (_active & cheat) != 0;   // trạng thái công tắc, bất kể master
    public static void Toggle(Cheat cheat) => _active ^= cheat;

    public static bool AlwaysHeadshot => Has(Cheat.AlwaysHeadshot);
    public static bool AutoAimHead => Has(Cheat.AutoAimHead);
    public static bool NoSpread => Has(Cheat.NoSpread);
    public static bool NoRecoil => Has(Cheat.NoRecoil);
    public static bool InfiniteAmmo => Has(Cheat.InfiniteAmmo);
    public static bool AlwaysMeleeCrit => Has(Cheat.AlwaysMeleeCrit);
    public static bool OneHitKill => Has(Cheat.OneHitKill);
}
