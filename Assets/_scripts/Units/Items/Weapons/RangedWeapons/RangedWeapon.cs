using UnityEngine;
[System.Serializable]
public class GunCurrentStats
{
    public float CurrentDamage { get; set; }
    public float CurrentOverRangeMultiplier { get; set; }
    public float CurrentFireRate { get; set; }
    public int CurrentMagazineCapacity { get; set; }
    public float CurrentReloadTime { get; set; }
    public float CurrentRange { get; set; }
    public float CurrentCritDamageMultiplier { get; set; }
    public float CurrentADSTime { get; set; }
    public float CurrentHipFireSpread { get; set; }
    public float CurrentADSSpread { get; set; }
    public float CurrentExplosionDamageCoefficient { get; set; }
    public float CurrentVerticalRecoil { get; set; }
    public float CurrentHorizontalRecoil { get; set; }
    public float CurrentDurability { get; set; }
    public float CurrentChanceToBleed { get; set; }
}
[System.Serializable]
public class RangedWeapon : IRepairable, ILethality
{
    [SerializeField] protected FireArmsBaseStats _baseStats;
    [SerializeField] protected Domain _ownerDomain;
    public Domain OwnerDomain
    {
        get { return this._ownerDomain; }
        set { this._ownerDomain = value; }
    }
    protected GunCurrentStats _effectiveStats = new GunCurrentStats();

    public GunCurrentStats EffectiveStats
    {
        get { return this._effectiveStats; }
    }
    public FireArmsBaseStats BaseStats
    {
        get { return this._baseStats; }
    }
    public RangedWeapon (FireArmsBaseStats baseStats, GunCurrentStats effectiveStats)
    {
        _baseStats = baseStats;
        _effectiveStats = effectiveStats;
    }
    public RangedWeapon() { }
    public void WeaponBasicSetup()
    {
        _effectiveStats.CurrentDamage = _baseStats.BaseDamage;
        _effectiveStats.CurrentOverRangeMultiplier = _baseStats.OverRangeMultiplier;
        _effectiveStats.CurrentFireRate = _baseStats.FireRate;
        _effectiveStats.CurrentMagazineCapacity = _baseStats.MagazineCapacity;
        _effectiveStats.CurrentReloadTime = _baseStats.ReloadTime;
        _effectiveStats.CurrentRange = _baseStats.Range;
        _effectiveStats.CurrentCritDamageMultiplier = _baseStats.CritDamageMultiplier;
        _effectiveStats.CurrentADSTime = _baseStats.ADSTime;
        _effectiveStats.CurrentExplosionDamageCoefficient = _baseStats.ExplosionDamageCoefficient;
        _effectiveStats.CurrentVerticalRecoil = _baseStats.VerticalRecoil;
        _effectiveStats.CurrentHorizontalRecoil = _baseStats.HorizontalRecoil;
        _effectiveStats.CurrentDurability = _baseStats.Durability;
        _effectiveStats.CurrentChanceToBleed = _baseStats.ChanceToBleed;
        _effectiveStats.CurrentADSSpread = _baseStats.ADSSpread;
        _effectiveStats.CurrentHipFireSpread = _baseStats.HipFireSpread;
    }
    public virtual void TakeDurabilityDamage(float damage)
    {
        _effectiveStats.CurrentDurability -= damage;
    }
    public virtual void Repair(float repairAmount)
    {
        _effectiveStats.CurrentDurability += repairAmount;
    }
    public float GetAttackRange()
    {
        return _effectiveStats.CurrentRange;
    }
    public void SetBaseStats(FireArmsBaseStats stats) 
    { 
        _baseStats = stats; 
    }
}

