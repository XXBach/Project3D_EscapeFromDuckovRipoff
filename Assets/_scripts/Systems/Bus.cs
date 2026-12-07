using UnityEngine;
using UnityEngine.Events;

public class Bus<T> where T : struct, IEvent
{
    public static event UnityAction<T> OnEvent;
    public static void Raise(T _event)
    {
        Debug.Log($"Event Raised: {typeof(T).Name}");
        OnEvent?.Invoke(_event);
    }
    public static void Raise() => OnEvent?.Invoke(default);
    public static void Reset() => OnEvent = null;
//#if UNITY_EDITOR
//    // Reset khi tắt Domain Reload
//    [UnityEngine.RuntimeInitializeOnLoadMethod(
//        UnityEngine.RuntimeInitializeLoadType.SubsystemRegistration)]
//#endif
}

public struct CharacterDied : IEvent
{
    public readonly CharacterDataManager _character;
    public CharacterDied(CharacterDataManager character) => _character = character;
}
public struct CharacterHungryAndThirsty : IEvent
{
    public readonly CharacterDataManager _character;
    public CharacterHungryAndThirsty(CharacterDataManager character) => _character = character;
}
public struct GameOver : IEvent
{

}
public struct AttackTriggered : IEvent
{
}
public struct Reload : IEvent
{
}
public struct Aim : IEvent
{
    public readonly bool _isAiming;
    public Aim(bool isAiming) => _isAiming = isAiming;
}
public struct BulletHitEnemy : IEvent
{
    public readonly CharacterDataManager _target;
    public BulletHitEnemy(CharacterDataManager target)
    {
        _target = target;
    }
}
public struct BulletHitPlayer : IEvent
{
    public readonly CharacterDataManager _target;
    public BulletHitPlayer(CharacterDataManager target)
    {
        _target = target;
    }
}
public struct MeleeHit : IEvent
{
    public readonly CharacterDataManager _target;
    public MeleeHit(CharacterDataManager target)
    {
        _target = target;
    }
}
public struct HealthChanged : IEvent
{
    public readonly CharacterDataManager _character;
    public HealthChanged(CharacterDataManager character) => _character = character;
}
public struct SpeedChange : IEvent
{
    public readonly CharacterDataManager _character;
    public SpeedChange(CharacterDataManager character) => _character = character;
}
public struct Dodge : IEvent
{
    public readonly bool IsInvincible;
    public Dodge(bool isInvincible) => IsInvincible = isInvincible;
}
public struct WeaponSwitch : IEvent
{
    public readonly PlayerGunBehavior _switchToWeapon;
    public WeaponSwitch(PlayerGunBehavior switchToWeapon) => _switchToWeapon = switchToWeapon;
}
public struct DamageDealt : IEvent
{
    public readonly CharacterDataManager _target;
    public readonly float _amount;
    public readonly bool _isCrit;        // headshot (gun) hoặc crit roll (melee)
    public readonly bool _isHeadshot;    // chỉ gun

    public DamageDealt(CharacterDataManager target, float amount, bool isCrit, bool isHeadshot)
    {
        _target = target;
        _amount = amount;
        _isCrit = isCrit;
        _isHeadshot = isHeadshot;
    }
}
public struct BulletAmmountChange : IEvent
{
    public readonly IBulletQuantitySource _source;
    public BulletAmmountChange(IBulletQuantitySource source) => _source = source;
}
public struct InventoryChanged : IEvent
{
    public readonly Inventory _inventory;
    public readonly int _slotIndex;
    public InventoryChanged(Inventory inventory, int slotIndex) {
        _inventory = inventory;
        _slotIndex = slotIndex;
    }
}