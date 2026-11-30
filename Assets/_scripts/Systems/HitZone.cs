using System.Collections.Generic;
using UnityEngine;

public enum HitZoneType
{
    Body = 0,
    Head = 1
}

/// <summary>
/// Gắn lên collider CON của nhân vật (Head / Body). Collider phải nằm trong _hitableMask của BulletManager.
/// Đừng để các HitZone chồng lên nhau, raycast sẽ trả về collider gần hơn nên kết quả không ổn định.
/// </summary>
[RequireComponent(typeof(Collider))]
public class HitZone : MonoBehaviour
{
    private static readonly List<HitZone> _all = new List<HitZone>();

    [SerializeField] private HitZoneType _type = HitZoneType.Body;
    [Tooltip("Hệ số damage riêng của vùng này (vd tay chân 0.8). Crit của headshot được tính riêng.")]
    [SerializeField] private float _damageMultiplier = 1f;

    private Collider _collider;
    private CharacterDataManager _owner;

    public HitZoneType Type => _type;
    public bool IsHead => _type == HitZoneType.Head;
    public float DamageMultiplier => _damageMultiplier;
    public CharacterDataManager Owner => _owner;
    public Vector3 AimPoint => _collider.bounds.center;

    private void Awake()
    {
        _collider = GetComponent<Collider>();
        _owner = GetComponentInParent<CharacterDataManager>();
    }

    private void OnEnable() => _all.Add(this);
    private void OnDisable() => _all.Remove(this);

    /// <summary>Dùng cho cheat AutoAimHead: tìm đầu gần nhất của phe khác trong tầm bắn.</summary>
    public static bool TryGetNearestHead(Vector3 from, float maxDistance, Domain shooterDomain, out HitZone result)
    {
        result = null;
        float best = maxDistance * maxDistance;
        for (int i = 0; i < _all.Count; i++)
        {
            HitZone z = _all[i];
            if (!z.IsHead || z._owner == null) continue;
            if (z._owner.GetDomain() == shooterDomain) continue;

            float d = (z.AimPoint - from).sqrMagnitude;
            if (d < best)
            {
                best = d;
                result = z;
            }
        }
        return result != null;
    }
}
