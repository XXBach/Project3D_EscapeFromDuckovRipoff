using System;
using UnityEngine;
[System.Serializable]
public class Handgun : RangedWeapon
{
    public FireArmsBaseStats BaseStats
    {
        get { return this._baseStats; }
    }
    public GunCurrentStats EffectiveStats
    {
        get { return this._effectiveStats; }
    }
    public Handgun(FireArmsBaseStats baseStats, GunCurrentStats effectiveStats) : base(baseStats, effectiveStats)
    {
        
    }

    public override void TakeDurabilityDamage(float damage)
    {
        base.TakeDurabilityDamage(damage);
    }
}
