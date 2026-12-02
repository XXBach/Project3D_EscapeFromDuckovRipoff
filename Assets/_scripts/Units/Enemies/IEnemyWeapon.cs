using UnityEngine;

/// <summary>
/// Hợp đồng chung cho mọi vũ khí của Enemy (cận chiến hoặc súng).
/// EnemyBehavior chỉ làm việc với interface này nên không cần biết enemy đang cầm loại vũ khí nào.
/// Kế thừa ILethality nên có sẵn GetAttackRange().
/// </summary>
public interface IEnemyWeapon : ILethality
{
    /// <summary>true khi vũ khí sẵn sàng đánh/bắn (hết cooldown, không đang reload, không đang vung).</summary>
    bool CanAttack { get; }

    /// <summary>Thực hiện 1 đòn đánh / 1 phát bắn. aimPoint là điểm cần ngắm (khoảng ngực player).</summary>
    void Attack(CharacterDataManager target, Vector3 aimPoint);

    /// <summary>Huỷ đòn đang thực hiện (dùng khi Game Over).</summary>
    void Cancel();
}
