using UnityEngine;

[CreateAssetMenu(fileName = "EnemyAIConfiguration", menuName = "Scriptable Objects/EnemyAIConfiguration")]
public class EnemyAIConfiguration : ScriptableObject
{
    [Header("Hearing")]
    [Tooltip("Bán kính 'vùng nghe' của Enemy. Nghe được khi: khoảng cách <= bán kính tiếng động + giá trị này. 0 = điếc")]
    [Min(0f)][SerializeField] private float _hearingRadius = 3f;
    [Tooltip("Tiếng động bị tường chắn thì bán kính phát âm nhân với hệ số này (0..1)")]
    [Range(0f, 1f)][SerializeField] private float _wallMuffle = 0.5f;

    [Header("Patrol")]
    [Tooltip("Chỉ đi tuần trong bán kính này tính từ điểm xuất phát")]
    [Min(0.5f)][SerializeField] private float _patrolRadius = 8f;

    [Header("Leash")]
    [Tooltip("Offset A: đang đuổi Player được phép vượt Patrol Radius thêm chừng này, quá thì quay về")]
    [Min(0f)][SerializeField] private float _chaseLeashOffset = 6f;
    [Tooltip("Offset B: đang quay về mà cách nhà quá (Patrol + A + B) thì teleport về")]
    [Min(0f)][SerializeField] private float _teleportOffset = 6f;
    [Tooltip("Quay về quá lâu (kẹt, bị chặn đường) thì teleport")]
    [Min(1f)][SerializeField] private float _maxReturnTime = 10f;
    [Min(0.1f)][SerializeField] private float _returnSpeedMultiplier = 1.5f;
    [Min(0.2f)][SerializeField] private float _arriveRadius = 1f;
    [Tooltip("Hồi đầy máu khi về nhà (chống kite từng chút một)")]
    [SerializeField] private bool _healOnReturn = true;

    public float HearingRadius => _hearingRadius;
    public float WallMuffle => _wallMuffle;
    public float PatrolRadius => _patrolRadius;
    public float ChaseLeashOffset => _chaseLeashOffset;
    public float TeleportOffset => _teleportOffset;
    public float MaxReturnTime => _maxReturnTime;
    public float ReturnSpeedMultiplier => _returnSpeedMultiplier;
    public float ArriveRadius => _arriveRadius;
    public bool HealOnReturn => _healOnReturn;

    public float SoftLeashRadius => _patrolRadius + _chaseLeashOffset;
    public float HardLeashRadius => SoftLeashRadius + _teleportOffset;
}
