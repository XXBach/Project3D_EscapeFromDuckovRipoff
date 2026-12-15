using UnityEngine;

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

public class CharacterDataManager : MonoBehaviour, ISpeedSource, IDamageable
{
    [SerializeField] private CharacterBaseStats _charBaseStats;
    [SerializeField] private Domain _charDomain = Domain.None;
    [SerializeField] private CharacterArmor _armor;
    [SerializeField] private StatusEffectController _statusEffects;
    public float EffectiveSpeed => GetEffectiveSpeed();
    private CharacterCurrentStats _charCurrentStats;
    private bool _isAiming;
    private float _weaponSpeedMultiplier = 1f;
    private float _weightSpeedMultiplier = 1f;
    private ISpeedModifierSource[] _speedSources = System.Array.Empty<ISpeedModifierSource>();
    private bool _isInvincible;
    private bool _isDead;
    public bool IsInvincible => _isInvincible;
    public bool IsDead => _isDead;
    public CharacterBaseStats BaseStats => _charBaseStats;
    public StatusEffectController StatusEffects => _statusEffects;


    private void Awake()
    {
        _charCurrentStats = new CharacterCurrentStats();
        _charCurrentStats.MaxHealth = _charBaseStats.MaxHealth;
        _charCurrentStats.CurrentHealth = _charBaseStats.MaxHealth;
        _charCurrentStats.CurrentSpeed = _charBaseStats.BaseSpeed;
        _charCurrentStats.MaxWeight = _charBaseStats.MaxWeight;
        _charCurrentStats.CurrentWeight = 0f;     // trước đây gán cứng 12.5; giờ do InventoryOwner của balo đặt
        _charCurrentStats.CurrentEyeSightRadius = _charBaseStats.BaseEyeSightRadius;
        _charCurrentStats.CurrentHungryness = _charBaseStats.Hungryness;
        _charCurrentStats.CurrentThirstyness = _charBaseStats.Thirstyness;
        _charCurrentStats.CurrentEyeSightViewAngle = _charBaseStats.BaseEyeSightViewAngle;
        if (_charDomain == Domain.Player)
        {
            Bus<Aim>.OnEvent += HandleAim;
            Bus<Dodge>.OnEvent += HandleDodge;
        }
        if (_armor == null) _armor = GetComponent<CharacterArmor>();
        if (_armor == null) _armor = gameObject.AddComponent<CharacterArmor>();  
        _statusEffects ??= GetComponent<StatusEffectController>();
        if (_statusEffects == null) _statusEffects = gameObject.AddComponent<StatusEffectController>();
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
        if (_isDead) return;      // đã chết thì không nhận thêm sát thương/hồi máu và không bắn CharacterDied lần nữa

        if (isTakeDamage)
        {
            if (IsInvincible) return;
            _charCurrentStats.CurrentHealth = Mathf.Max(0f, _charCurrentStats.CurrentHealth - changeAmount);
            Bus<HealthChanged>.Raise(new HealthChanged(this));
            if (_charCurrentStats.CurrentHealth <= 0f) Die();
        }
        else
        {
            _charCurrentStats.CurrentHealth = Mathf.Min(_charCurrentStats.MaxHealth, _charCurrentStats.CurrentHealth + changeAmount);
            Bus<HealthChanged>.Raise(new HealthChanged(this));
        }
    }
    public void TakeHit(HitInfo hit)
    {
        if (_isDead || _isInvincible) return;       // đang lăn né: không mất máu, không dính bleed

        float armor = _armor != null ? _armor.GetArmor(hit.Zone) : 0f;
        float mult = DamageCalculator.ArmorMultiplier(armor, hit.ArmorPenPercent, hit.ArmorPenFlat);
        float finalDamage = hit.Damage * mult;

        HealthChange(finalDamage, true);

        // Giáp càng dày càng khó chảy máu
        if (!_isDead && hit.BleedChance > 0f && Random.value < hit.BleedChance * mult)
            _statusEffects.ApplyBleeding();

        Bus<DamageDealt>.Raise(new DamageDealt(this, finalDamage, hit.IsCrit, hit.IsHeadshot, mult));
    }
    private void Die()
    {
        _isDead = true;
        if (_charDomain == Domain.Player)
        {
            Bus<GameOver>.Raise();
            Bus<CharacterDied>.Raise(new CharacterDied(this));
        }
        else
        {
            // Enemy: KHÔNG Destroy ở đây nữa để EnemyDeathHandler kịp rớt loot.
            // Enemy nào chưa có EnemyDeathHandler thì vẫn bị hủy như cũ.
            Bus<CharacterDied>.Raise(new CharacterDied(this));
            if (GetComponent<EnemyDeathHandler>() == null) Destroy(gameObject);
        }
    }

    public void SpeedChange(float changeMultiplier, bool isSlowdown)
    {
        if (isSlowdown) _charCurrentStats.CurrentSpeed = Mathf.Min(_charCurrentStats.CurrentSpeed, (_charCurrentStats.CurrentSpeed * changeMultiplier));
        else _charCurrentStats.CurrentSpeed = Mathf.Max(_charCurrentStats.CurrentSpeed, (_charCurrentStats.CurrentSpeed * changeMultiplier));
        _charCurrentStats.CurrentSpeed = Mathf.Clamp(_charCurrentStats.CurrentSpeed, 0f, 30f);
        Bus<SpeedChange>.Raise(new SpeedChange(this));
    }

    /// <summary>
    /// Đặt thẳng cân nặng (thay cho WeightChange cũ: nó gán cứng 12.5 và gọi SpeedChange(CurrentSpeed, true)
    /// nên tốc độ bị nhân với chính nó). Quá MaxWeight thì giảm tốc độ qua hệ số riêng.
    /// </summary>
    public void SetCurrentWeight(float weight)
    {
        _charCurrentStats.CurrentWeight = Mathf.Max(0f, weight);
        float max = Mathf.Max(0.01f, _charCurrentStats.MaxWeight);
        _weightSpeedMultiplier = _charCurrentStats.CurrentWeight <= max
            ? 1f
            : Mathf.Clamp(max / _charCurrentStats.CurrentWeight, 0.4f, 1f);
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

    public float GetMaxHealth() => _charCurrentStats.MaxHealth;
    public float GetCurrentHealth() => _charCurrentStats.CurrentHealth;
    public float GetCurrentSpeed() => _charCurrentStats.CurrentSpeed;
    public float GetMaxWeight() => _charCurrentStats.MaxWeight;
    public float GetCurrentWeight() => _charCurrentStats.CurrentWeight;
    public float GetCurrentEyeSightRadius() => _charCurrentStats.CurrentEyeSightRadius;
    public float GetCurrentEyeSightViewAngle() => _charCurrentStats.CurrentEyeSightViewAngle;
    public float GetCurrentHungryness() => _charCurrentStats.CurrentHungryness;
    public float GetCurrentThirstyness() => _charCurrentStats.CurrentThirstyness;
    public Domain GetDomain() => this._charDomain;

    public void HandleAim(Aim aimEvent)
    {
        _isAiming = aimEvent._isAiming;
    }
    public void SetWeaponSpeedMultiplier(float multiplier)
    {
        _weaponSpeedMultiplier = Mathf.Max(0f, multiplier);
    }

    // Tốc độ thực tế = tốc độ gốc × hệ số vũ khí × hệ số quá tải cân nặng
    public float GetEffectiveSpeed()
    {
        float multiplier = _weightSpeedMultiplier;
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
