using System.Text;
using UnityEngine;

/// <summary>Đồ ăn / nước / thuốc. Trường nào = 0 (hoặc tắt) thì không có tác dụng đó.</summary>
[CreateAssetMenu(fileName = "ConsumableStats", menuName = "Scriptable Objects/ConsumableStats")]
public class ConsumableStats : ItemIdentifier
{
    private const float MaxNeed = 100f;   // khớp Clamp(0, 100) của Hungryness / Thirstyness trong CharacterDataManager

    [Header("Consumable Effects")]
    [SerializeField] private float _healAmount;
    [SerializeField] private float _hungerRestore;
    [SerializeField] private float _thirstRestore;
    [SerializeField] private bool _stopsBleeding;

    public float HealAmount => _healAmount;
    public float HungerRestore => _hungerRestore;
    public float ThirstRestore => _thirstRestore;
    public bool StopsBleeding => _stopsBleeding;

    /// <summary>Có tác dụng thật không? Dùng để khỏi tốn item vô ích (đầy máu mà vẫn uống băng gạc...).</summary>
    public bool CanUse(CharacterDataManager user)
    {
        if (user == null || user.IsDead) return false;
        if (_healAmount > 0f && user.GetCurrentHealth() < user.GetMaxHealth()) return true;
        if (_hungerRestore > 0f && user.GetCurrentHungryness() < MaxNeed) return true;
        if (_thirstRestore > 0f && user.GetCurrentThirstyness() < MaxNeed) return true;
        if (_stopsBleeding && user.StatusEffects != null && user.StatusEffects.IsBleeding) return true;
        return false;
    }

    /// <returns>true nếu đã dùng (caller trừ 1 item).</returns>
    public bool Use(CharacterDataManager user)
    {
        if (!CanUse(user)) return false;

        if (_healAmount > 0f) user.HealthChange(_healAmount, false);
        // Lưu ý: tham số isMoreHungry/isMoreThirsty = true thực chất là TĂNG chỉ số (100 = no/đủ nước)
        if (_hungerRestore > 0f) user.HungrinessChange(_hungerRestore, true);
        if (_thirstRestore > 0f) user.ThirstynessChange(_thirstRestore, true);
        if (_stopsBleeding && user.StatusEffects != null) user.StatusEffects.StopBleeding();
        return true;
    }

    public override string GetStatsDescription()
    {
        var sb = new StringBuilder();
        if (_healAmount > 0f) sb.Append($"Hồi máu: +{_healAmount:0.#}  ");
        if (_hungerRestore > 0f) sb.Append($"No: +{_hungerRestore:0.#}  ");
        if (_thirstRestore > 0f) sb.Append($"Hết khát: +{_thirstRestore:0.#}  ");
        if (_stopsBleeding) sb.Append("Cầm máu  ");
        sb.Append("\n(Chuột phải để dùng)");
        return sb.ToString();
    }
}