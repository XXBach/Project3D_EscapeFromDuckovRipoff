using UnityEngine;
public enum Domain
{
    None = 0,
    Player = 1,
    Enemy = 2
}

public enum PlayerState
{
    Normal = 0,
    Dodge = 1,
    Interacting = 2,
    Looting = 3,
    Dead = 4
}

public enum EnemyState
{
    Idle = 0,
    Patrol = 1,
    Chase = 2,
    Attack = 3,
    Dead = 4,
    Return = 5     // quay về điểm xuất phát
}
public enum FireMode
{
    Auto = 0,      // giữ chuột bắn liên tục (mặc định, giữ hành vi cũ)
    Manual = 1,    // mỗi lần bấm 1 viên
    Burst = 2      // mỗi lần bấm 1 loạt
}
public enum WeaponHoldType
{
    Pistol = 0,
    Rifle = 1
}