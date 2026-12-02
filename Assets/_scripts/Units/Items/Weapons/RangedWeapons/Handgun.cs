using System;
using UnityEngine;
[System.Serializable]
public class Handgun : RangedWeapon
{
    public Handgun() : base() { }
    public Handgun(FireArmsBaseStats baseStats, GunCurrentStats effectiveStats) : base(baseStats, effectiveStats)
    {
        
    }

    public override void TakeDurabilityDamage(float damage)
    {
        base.TakeDurabilityDamage(damage);
    }
}
