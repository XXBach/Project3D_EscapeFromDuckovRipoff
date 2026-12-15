using UnityEngine;

/// <summary>Gắn cùng object với CharacterDataManager. Giáp = giáp gốc (Inspector) + giáp trang bị (EquipmentController đặt).</summary>
public class CharacterArmor : MonoBehaviour
{
    [SerializeField] private float _headArmor;
    [SerializeField] private float _bodyArmor;

    private float _headEquipped;
    private float _bodyEquipped;

    public float HeadArmor => _headArmor + _headEquipped;
    public float BodyArmor => _bodyArmor + _bodyEquipped;

    public float GetArmor(HitZoneType zone) => zone == HitZoneType.Head ? HeadArmor : BodyArmor;

    public void SetEquippedArmor(HitZoneType zone, float value)
    {
        value = Mathf.Max(0f, value);
        if (zone == HitZoneType.Head) _headEquipped = value;
        else _bodyEquipped = value;
    }
}
