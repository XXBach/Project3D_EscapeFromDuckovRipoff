using UnityEngine;

[System.Serializable]
public class MeleeWeaponCurrentStats
{
    public float CurrentDamage { get; set; }
    public float CurrentAttackSpeed { get; set; }
    public float CurrentStaminaCost { get; set; }
    public float CurrentArmorPenetrationLevel { get; set; }
    public float CurrentCritChance { get; set; }
    public float CurrentCritDamageMultiplier { get; set; }
    public float CurrentChanceToBleed { get; set; }
    public float CurrentDurability { get; set; }
}
[System.Serializable]
public class MeleeWeapon : IRepairable, ILethality
{
    [SerializeField] protected MeleeBaseStats _baseStats;
    [SerializeField] private Collider _weaponCollider;
    protected MeleeWeaponCurrentStats _effectiveStats = new MeleeWeaponCurrentStats();
    public MeleeWeaponCurrentStats EffectiveStats
    {
        get { return this._effectiveStats; }
    }
    public MeleeBaseStats BaseStats
    {
        get { return this._baseStats; }
    }
    public MeleeWeapon(MeleeBaseStats baseStats, MeleeWeaponCurrentStats effectiveStats)
    {
        _baseStats = baseStats;
        _effectiveStats = effectiveStats;
    }
    public MeleeWeapon()
    {

    }
    public void WeaponBasicSetup()
    {
        _effectiveStats.CurrentDamage = _baseStats.BaseDamage;
        _effectiveStats.CurrentAttackSpeed = _baseStats.AttackSpeed;
        _effectiveStats.CurrentStaminaCost = _baseStats.StaminaCost;
        _effectiveStats.CurrentArmorPenetrationLevel = _baseStats.ArmorPenetrationLevel;
        _effectiveStats.CurrentCritChance = _baseStats.CritChance;
        _effectiveStats.CurrentCritDamageMultiplier = _baseStats.CritDamageMultiplier;
        _effectiveStats.CurrentChanceToBleed = _baseStats.ChanceToBleed;
        _effectiveStats.CurrentDurability = _baseStats.Durability;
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
        return _weaponCollider.bounds.extents.y;
    }
    public void SetBaseStats(MeleeBaseStats stats) 
    { 
        _baseStats = stats; 
    }
}
