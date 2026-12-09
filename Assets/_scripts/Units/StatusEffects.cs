using UnityEngine;
public interface IStatusEffect
{
    void Tick(float dt);
    bool IsExpired { get; }
}

/// <summary>Chảy máu: sát thương thật (không qua giáp) theo từng nhịp, cộng dồn tối đa N lần. Đủ stack thì chỉ làm mới thời lượng.</summary>
public class BleedingEffect : IStatusEffect
{
    private readonly float _tickInterval = 0.5f;

    private readonly CharacterDataManager _target;
    private readonly float _damagePerSecond;
    private readonly float _duration;
    private readonly int _maxStacks;

    private float _remaining;
    private float _tickTimer;
    private int _stacks = 1;

    public int Stacks => _stacks;
    public bool IsExpired => _remaining <= 0f;

    public BleedingEffect(CharacterDataManager target, float damagePerSecond, float duration, int maxStacks, float tickInterval = 0.5f)
    {
        _target = target;
        _damagePerSecond = damagePerSecond;
        _duration = duration;
        _maxStacks = maxStacks < 1 ? 1 : maxStacks;
        _tickInterval = Mathf.Max(0.05f, tickInterval);
        _remaining = duration;
    }

    public void AddStack()
    {
        if (_stacks < _maxStacks) _stacks++;
        _remaining = _duration;               // luôn làm mới thời lượng
    }

    public void Tick(float dt)
    {
        _remaining -= dt;
        _tickTimer += dt;
        while (_tickTimer >= _tickInterval)
        {
            _tickTimer -= _tickInterval;
            _target.HealthChange(_damagePerSecond * _stacks * _tickInterval, true);
        }
    }
}
