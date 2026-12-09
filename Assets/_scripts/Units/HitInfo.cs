using UnityEngine;

/// <summary>Gói dữ liệu của MỘT lần trúng đòn. Mọi nguồn sát thương (đạn, cận chiến, pellet, grenade) đều tạo struct này.</summary>
public struct HitInfo
{
    public float Damage;            // sát thương trước giáp (đã nhân zone / headshot / crit)
    public float ArmorPenPercent;   // 0..1
    public float ArmorPenFlat;
    public float BleedChance;       // 0..1
    public bool IsHeadshot;
    public bool IsCrit;             // headshot (súng) hoặc crit roll (cận chiến), chỉ để hiển thị / log
    public HitZoneType Zone;
    public Domain SourceDomain;
    public Vector3 Point;
    public Vector3 Direction;
}

public interface IDamageable
{
    void TakeHit(HitInfo hit);
}
