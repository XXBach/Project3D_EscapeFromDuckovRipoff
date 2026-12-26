using NUnit.Framework;
using UnityEngine;
using System.Collections.Generic;
[CreateAssetMenu(fileName = "FireArmsBaseStats", menuName = "Scriptable Objects/FireArmsBaseStats")]
public class FireArmsBaseStats : ItemIdentifier
{
    [Header("Base Stats")]
    [SerializeField] private float _baseDamage;
    [SerializeField] private float _overRangeMultiplier;
    [SerializeField] private float _fireRate;
    [SerializeField] private int _magazineCapacity;
    [SerializeField] private float _reloadTime;
    [SerializeField] private float _bulletSpeed;
    [SerializeField] private float _range;
    [SerializeField] private float _critDamageMultiplier;
    [SerializeField] private float _soundRange;
    [SerializeField] private float _adsTime;
    [SerializeField] private float _movementSpeedCoefficient;
    [SerializeField] private float _adsMovementCoefficient;
    [SerializeField] private float _explosionDamageCoefficient;
    [SerializeField] private float _hipFireSpread;
    [SerializeField] private float _adsSpread;
    [SerializeField] private float _verticalRecoil;
    [SerializeField] private float _horizontalRecoil;
    [SerializeField] private float _durability;
    [SerializeField] private float _chanceToBleed;
    [SerializeField] private List<AmmoBaseStats> _compatibleAmmo = new List<AmmoBaseStats>();

    [Header("Configurations")]
    [SerializeField] private float _recoilADSCoefficient;
    [SerializeField] private float _recoilRecoverySpeed;
    [SerializeField] private float _recoilRecoveryDelay;
    [SerializeField] private float _maxSpread;
    [SerializeField] private float _recoilToDegreesCoefficient;
    [SerializeField] private WeaponView _viewPrefab;


    [Header("Fire Mode")]
    [SerializeField] private FireMode _fireMode = FireMode.Auto;
    [Tooltip("Chỉ dùng khi Fire Mode = Burst: số viên mỗi loạt")]
    [SerializeField] private int _burstCount = 3;
    [Tooltip("Chỉ dùng khi Fire Mode = Burst: giây giữa 2 viên trong 1 loạt. Với Burst, FireRate = số loạt/giây tối đa")]
    [SerializeField] private float _burstInterval = 0.06f;
    [Header("Animation")]
    [SerializeField] private WeaponHoldType _holdType = WeaponHoldType.Pistol;
    public WeaponHoldType HoldType => _holdType;
    public float BaseDamage { get { return _baseDamage; } }
    public float OverRangeMultiplier { get { return _overRangeMultiplier; } }
    public float FireRate { get { return _fireRate; } }
    public int MagazineCapacity { get { return _magazineCapacity; } }
    public float ReloadTime { get { return _reloadTime; } }
    public float BulletSpeed { get { return _bulletSpeed; } }
    public float Range { get { return _range; } }
    public float CritDamageMultiplier { get { return _critDamageMultiplier; } }
    public float SoundRange { get { return _soundRange; } }
    public float ADSTime { get { return _adsTime; } }
    public float MovementSpeedCoefficient { get { return _movementSpeedCoefficient; } }
    public float ADSMovementCoefficient { get { return _adsMovementCoefficient; } }
    public float ExplosionDamageCoefficient { get { return _explosionDamageCoefficient; } }
    public float HipFireSpread { get { return _hipFireSpread; } }
    public float ADSSpread { get { return _adsSpread; } }
    public float VerticalRecoil { get { return _verticalRecoil; } }
    public float HorizontalRecoil { get { return _horizontalRecoil; } }
    public float Durability { get { return _durability; } }
    public float ChanceToBleed { get { return _chanceToBleed; } }
    public float RecoilADSCoefficient { get { return _recoilADSCoefficient; } }
    public float RecoilRecoverySpeed { get { return _recoilRecoverySpeed; } }
    public float RecoilRecoveryDelay { get { return _recoilRecoveryDelay; } }
    public float MaxSpread { get { return _maxSpread; } }
    public float RecoilToDegreesCoefficient { get { return _recoilToDegreesCoefficient; } }
    public List<AmmoBaseStats> CompatibleAmmo { get { return _compatibleAmmo; } }
    public FireMode FireMode { get { return _fireMode; } }
    public int BurstCount { get { return _burstCount; } }
    public float BurstInterval { get { return _burstInterval; } }
    public WeaponView ViewPrefab => _viewPrefab;

}
