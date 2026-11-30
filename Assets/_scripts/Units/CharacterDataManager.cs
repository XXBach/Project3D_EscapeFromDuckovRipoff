using System.Runtime.CompilerServices;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
[System.Serializable]
public class CharacterCurrentStats
{
    public float MaxHealth;
    public float CurrentHealth;
    public float CurrentSpeed;
    public float MaxWeight;
    public float CurrentWeight;
    public float CurrentEyeSightRadius;
    public float CurrentEyeSightViewAngle;
    public float CurrentHungryness;
    public float CurrentThirstyness;
}

public class CharacterDataManager : MonoBehaviour, ISpeedSource
{
    [SerializeField] private CharacterBaseStats _charBaseStats;
    [SerializeField] private Domain _charDomain = Domain.None;
    public float EffectiveSpeed => GetEffectiveSpeed();
    private CharacterCurrentStats _charCurrentStats;
    private bool _isAiming;
    private float _weaponSpeedMultiplier = 1f;
    private ISpeedModifierSource[] _speedSources = System.Array.Empty<ISpeedModifierSource>();
    private bool _isInvincible;
    public bool IsInvincible => _isInvincible;
    public CharacterBaseStats BaseStats => _charBaseStats;
    private void Awake()
    {
        _charCurrentStats = new CharacterCurrentStats();
        _charCurrentStats.MaxHealth = _charBaseStats.MaxHealth;
        _charCurrentStats.CurrentHealth = _charBaseStats.MaxHealth;
        _charCurrentStats.CurrentSpeed = _charBaseStats.BaseSpeed;
        _charCurrentStats.MaxWeight = _charBaseStats.MaxWeight;
        _charCurrentStats.CurrentWeight = 12.5f;
        _charCurrentStats.CurrentEyeSightRadius = _charBaseStats.BaseEyeSightRadius;
        _charCurrentStats.CurrentHungryness = _charBaseStats.Hungryness;
        _charCurrentStats.CurrentThirstyness = _charBaseStats.Thirstyness;
        _charCurrentStats.CurrentEyeSightViewAngle = _charBaseStats.BaseEyeSightViewAngle;
        if(_charDomain == Domain.Player)
        {
            Bus<Aim>.OnEvent += HandleAim;
            Bus<Dodge>.OnEvent += HandleDodge;
        }
    }
    private void Start()
    {
        RefreshSpeedSources();
    }
    public void RefreshSpeedSources()
    {
        _speedSources = GetComponentsInChildren<ISpeedModifierSource>(true);
    }
    public void HealthChange(float changeAmount, bool isTakeDamage)
    {
        
        if (isTakeDamage)
        {
            if (IsInvincible) return;
            if(_charCurrentStats.CurrentHealth <= 0)
            {
                if (_charDomain == Domain.Enemy)
                {
                    Destroy(this.gameObject);
                    Bus<CharacterDied>.Raise(new CharacterDied(this));
                }
                else
                {
                    Bus<GameOver>.Raise();
                    Bus<CharacterDied>.Raise(new CharacterDied(this));
                }
            }
            else
            {
                _charCurrentStats.CurrentHealth -= changeAmount;
                if (_charCurrentStats.CurrentHealth <= 0)
                {
                    if (_charDomain == Domain.Enemy)
                    {
                        Destroy(this.gameObject);
                        Bus<CharacterDied>.Raise(new CharacterDied(this));
                    }
                    else
                    {
                        Bus<GameOver>.Raise();
                        Bus<CharacterDied>.Raise(new CharacterDied(this));
                    }
                }
            }
            Debug.Log($"Health changed for character: {this.name}, new health: {_charCurrentStats.CurrentHealth}");
            Bus<HealthChanged>.Raise(new HealthChanged(this));
        }
        else
        {
            _charCurrentStats.CurrentHealth += changeAmount;
            Bus<HealthChanged>.Raise(new HealthChanged(this));
        }
    }
    public void SpeedChange (float changeMultiplier, bool isSlowdown)
    {
        if (isSlowdown) _charCurrentStats.CurrentSpeed = Mathf.Min(_charCurrentStats.CurrentSpeed, (_charCurrentStats.CurrentSpeed * changeMultiplier));
        else _charCurrentStats.CurrentSpeed = Mathf.Max(_charCurrentStats.CurrentSpeed, (_charCurrentStats.CurrentSpeed * changeMultiplier));
        _charCurrentStats.CurrentSpeed = Mathf.Clamp(_charCurrentStats.CurrentSpeed, 0f, 30f);
        Bus<SpeedChange>.Raise(new SpeedChange(this));
    }
    public void WeightChange(float changeAmount, bool isHeavier)
    {
        if (!isHeavier) _charCurrentStats.CurrentWeight = Mathf.Min(_charCurrentStats.CurrentWeight, (_charCurrentStats.CurrentWeight - changeAmount));
        else
        {
            _charCurrentStats.CurrentWeight = Mathf.Max(_charCurrentStats.CurrentWeight, (_charCurrentStats.CurrentWeight + changeAmount));
            if (_charCurrentStats.CurrentWeight >= _charCurrentStats.MaxWeight) SpeedChange(_charCurrentStats.CurrentSpeed, true);
        }
        _charCurrentStats.CurrentWeight = Mathf.Clamp(_charCurrentStats.CurrentWeight, 12.5f, _charCurrentStats.MaxWeight);
    }
    public void EyeSightRadiusChange(float changeAmount, bool isNearerSight)
    {
        if (isNearerSight) _charCurrentStats.CurrentEyeSightRadius = Mathf.Min(_charCurrentStats.CurrentEyeSightRadius, (_charCurrentStats.CurrentEyeSightRadius - changeAmount));
        else _charCurrentStats.CurrentEyeSightRadius = Mathf.Max(_charCurrentStats.CurrentEyeSightRadius, (_charCurrentStats.CurrentEyeSightRadius + changeAmount));
        _charCurrentStats.CurrentEyeSightRadius = Mathf.Clamp(_charCurrentStats.CurrentEyeSightRadius, 1f, 100f);
    }
    public void EyeSightViewAngleChange(float changeAmount, bool isNearerSight)
    {
        if (isNearerSight) _charCurrentStats.CurrentEyeSightViewAngle = Mathf.Min(_charCurrentStats.CurrentEyeSightViewAngle, (_charCurrentStats.CurrentEyeSightViewAngle - changeAmount));
        else _charCurrentStats.CurrentEyeSightViewAngle = Mathf.Max(_charCurrentStats.CurrentEyeSightViewAngle, (_charCurrentStats.CurrentEyeSightViewAngle + changeAmount));
        _charCurrentStats.CurrentEyeSightViewAngle = Mathf.Clamp(_charCurrentStats.CurrentEyeSightViewAngle, 1f, 160f);
    }
    public void HungrinessChange(float changeAmount, bool isMoreHungry)
    {
        if (!isMoreHungry) _charCurrentStats.CurrentHungryness = Mathf.Min(_charCurrentStats.CurrentHungryness, (_charCurrentStats.CurrentHungryness - changeAmount));
        else _charCurrentStats.CurrentHungryness = Mathf.Max(_charCurrentStats.CurrentHungryness, (_charCurrentStats.CurrentHungryness + changeAmount));
        _charCurrentStats.CurrentHungryness = Mathf.Clamp(_charCurrentStats.CurrentHungryness, 0f, 100f);
        if (_charCurrentStats.CurrentHungryness <= 0f) Bus<CharacterHungryAndThirsty>.Raise(new CharacterHungryAndThirsty(this));
    }
    public void ThirstynessChange(float changeAmount, bool isMoreThirsty)
    {
        if (!isMoreThirsty) _charCurrentStats.CurrentThirstyness = Mathf.Min(_charCurrentStats.CurrentThirstyness, (_charCurrentStats.CurrentThirstyness - changeAmount));
        else _charCurrentStats.CurrentThirstyness = Mathf.Max(_charCurrentStats.CurrentThirstyness, (_charCurrentStats.CurrentThirstyness + changeAmount));
        _charCurrentStats.CurrentThirstyness = Mathf.Clamp(_charCurrentStats.CurrentThirstyness, 0f, 100f);
        if (_charCurrentStats.CurrentThirstyness <= 0f) Bus<CharacterHungryAndThirsty>.Raise(new CharacterHungryAndThirsty(this));
    }
    
    public float GetMaxHealth()
    {
        return _charCurrentStats.MaxHealth;
    }
    public float GetCurrentHealth()
    {
        return _charCurrentStats.CurrentHealth;
    }
    public float GetCurrentSpeed()
    {
        return _charCurrentStats.CurrentSpeed;
    }
    public float GetMaxWeight()
    {
        return _charCurrentStats.MaxWeight;
    }
    public float GetCurrentWeight()
    {
        return _charCurrentStats.CurrentWeight;
    }
    public float GetCurrentEyeSightRadius()
    {
        return _charCurrentStats.CurrentEyeSightRadius;
    }
    public float GetCurrentEyeSightViewAngle()
    {
        return _charCurrentStats.CurrentEyeSightViewAngle;
    }
    public float GetCurrentHungryness()
    {
        return _charCurrentStats.CurrentHungryness;
    }
    public float GetCurrentThirstyness()
    {
        return _charCurrentStats.CurrentThirstyness;
    }
    public Domain GetDomain()
    {
        return this._charDomain;
    }
    public void HandleAim(Aim aimEvent)
    {
        _isAiming = aimEvent._isAiming;
    }
    public void SetWeaponSpeedMultiplier(float multiplier)
    {
        _weaponSpeedMultiplier = Mathf.Max(0f, multiplier);
    }

    // Tốc độ thực tế = tốc độ gốc (đã tính cân nặng/debuff) × hệ số vũ khí
    public float GetEffectiveSpeed()
    {
        float multiplier = 1f;
        foreach (var source in _speedSources)
            multiplier *= source.SpeedMultiplier;
        return _charCurrentStats.CurrentSpeed * multiplier;
    }
    private void OnDestroy()
    {
        if (_charDomain == Domain.Player)
        {
            Bus<Aim>.OnEvent -= HandleAim;
            Bus<Dodge>.OnEvent -= HandleDodge;
        }
    }

    public void HandleDodge(Dodge dodgeEvent)
    {
        _isInvincible = dodgeEvent.IsInvincible;
    }
}
