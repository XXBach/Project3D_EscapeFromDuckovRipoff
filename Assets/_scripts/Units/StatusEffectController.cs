using System.Collections.Generic;
using UnityEngine;
using static NoiseEmitted;

/// <summary>Giữ danh sách status effect của 1 nhân vật và gọi Tick mỗi frame. CharacterDataManager tự thêm nếu thiếu.</summary>
public class StatusEffectController : MonoBehaviour
{
    [Header("Bleeding (mặc định theo tài liệu: 2 dmg/s, 5s, tối đa 3 stack)")]
    [Header("Bleeding")]
    [SerializeField] private float _bleedDamagePerSecond = 20f;   // đổi giá trị mặc định
    [SerializeField] private float _bleedDuration = 10f;
    [SerializeField] private int _bleedMaxStacks = 3;
    [SerializeField] private float _bleedTickInterval = 1f;       // thêm field này

    [Header("Debug (chỉ đọc khi Play)")]
    [SerializeField] private int _debugBleedStacks;

    private readonly List<IStatusEffect> _effects = new List<IStatusEffect>();
    private CharacterDataManager _owner;

    private void Awake() => _owner = GetComponent<CharacterDataManager>();

    public void ApplyBleeding()
    {
        for (int i = 0; i < _effects.Count; i++)
        {
            if (_effects[i] is BleedingEffect bleeding)
            {
                bleeding.AddStack();
                Bus<BleedChanged>.Raise(new BleedChanged(_owner, bleeding.Stacks));
                return;
            }
        }
        _effects.Add(new BleedingEffect(_owner, _bleedDamagePerSecond, _bleedDuration, _bleedMaxStacks, _bleedTickInterval));
        Bus<BleedChanged>.Raise(new BleedChanged(_owner, 1));
    }

    public void ClearAll() => _effects.Clear();     // dùng cho băng gạc sau này
    public bool IsBleeding
    {
        get
        {
            for (int i = 0; i < _effects.Count; i++)
                if (_effects[i] is BleedingEffect) return true;
            return false;
        }
    }

    /// <returns>true nếu đang chảy máu và đã cầm được.</returns>
    public bool StopBleeding()
    {
        bool removed = false;
        for (int i = _effects.Count - 1; i >= 0; i--)
        {
            if (_effects[i] is BleedingEffect) { _effects.RemoveAt(i); removed = true; }
        }
        if (removed)
        {
            _debugBleedStacks = 0;
            Bus<BleedChanged>.Raise(new BleedChanged(_owner, 0));
        }
        return removed;
    }

    private void Update()
    {
        if (_owner == null || _owner.IsDead) { _effects.Clear(); _debugBleedStacks = 0; return; }

        float dt = Time.deltaTime;
        int stacks = 0;
        for (int i = _effects.Count - 1; i >= 0; i--)
        {
            _effects[i].Tick(dt);                                   // dòng bị thiếu
            if (_effects[i].IsExpired)
            {
                if (_effects[i] is BleedingEffect) Bus<BleedChanged>.Raise(new BleedChanged(_owner, 0));
                _effects.RemoveAt(i);
                continue;
            }
            if (_effects[i] is BleedingEffect b) stacks = b.Stacks;
        }
        _debugBleedStacks = stacks;
    }
}
