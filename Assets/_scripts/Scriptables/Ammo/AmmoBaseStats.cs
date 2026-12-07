using UnityEngine;

[CreateAssetMenu(fileName = "AmmoBaseStats", menuName = "Scriptable Objects/AmmoBaseStats")]
public class AmmoBaseStats : ItemIdentifier
{
    [Header("Ammo Base Stats")]
    [SerializeField] private float _damageCoefficient;
    [SerializeField] private float _speed;
    [SerializeField] private int _armorPenetrationLevel;
    [SerializeField] private float _armorBreak;
    [SerializeField] private float _weaponWearOut;
    [SerializeField] private float _debuffChanceCoefficient;
    [SerializeField] private float _chanceToBleed;

    [Header("Ammo Visual Data")]
    [SerializeField] private Transform _ammoVisualPrefab;
    
    public float DamageCoefficient { get { return _damageCoefficient; } }
    public float Speed { get { return _speed; } }
    public int ArmorPenetrationLevel { get { return _armorPenetrationLevel; } }
    public float ArmorBreak { get { return _armorBreak; } }
    public float WeaponWearOut { get { return _weaponWearOut; } }
    public float DebuffChanceCoefficient { get { return _debuffChanceCoefficient; } }
    public float ChanceToBleed { get { return _chanceToBleed; } }
    public Transform AmmoVisualPrefab { get { return _ammoVisualPrefab; } }
}
