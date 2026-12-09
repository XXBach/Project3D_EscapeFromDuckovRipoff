using UnityEngine;

/// <summary>Gắn cùng object với CharacterDataManager. Không có component này = giáp 0.</summary>
public class CharacterArmor : MonoBehaviour
{
    [SerializeField] private float _headArmor;
    [SerializeField] private float _bodyArmor;

    public float HeadArmor => _headArmor;
    public float BodyArmor => _bodyArmor;

    public float GetArmor(HitZoneType zone) => zone == HitZoneType.Head ? _headArmor : _bodyArmor;
}
