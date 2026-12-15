using UnityEngine;

/// <summary>Giáp đầu / giáp thân. Zone dùng lại HitZoneType (Head / Body). Category của asset nên đặt là Equipment.</summary>
[CreateAssetMenu(fileName = "ArmorStats", menuName = "Scriptable Objects/ArmorStats")]
public class ArmorStats : ItemIdentifier
{
    [Header("Armor Stats")]
    [SerializeField] private HitZoneType _zone = HitZoneType.Body;
    [Tooltip("Cùng thang với CharacterArmor: sát thương nhận = 100 / (100 + giáp)")]
    [SerializeField] private float _armorValue;

    public HitZoneType Zone => _zone;
    public float ArmorValue => _armorValue;

    public override string GetStatsDescription()
    {
        float reduction = _armorValue / (100f + _armorValue) * 100f;
        string part = _zone == HitZoneType.Head ? "đầu" : "thân";
        return $"Giáp {part}: {_armorValue:0.#} (giảm ~{reduction:0}% sát thương)";
    }
}