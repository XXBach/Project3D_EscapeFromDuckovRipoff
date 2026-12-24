using UnityEngine;
using UnityEngine.Events;

public class Bus<T> where T : struct, IEvent
{
    public static event UnityAction<T> OnEvent;
    // Đã bỏ Debug.Log ở đây: các event như Aim/HealthChanged bắn mỗi frame sẽ làm Console ngập log và chậm game.
    public static void Raise(T _event) => OnEvent?.Invoke(_event);
    public static void Raise() => OnEvent?.Invoke(default);
    public static void Reset() => OnEvent = null;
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
public struct GameOver : IEvent { }
public struct AttackTriggered : IEvent
{
    public readonly bool _isFirstPress;   // true ở frame vừa bấm chuột (Manual / Burst chỉ nhận frame này)
    public AttackTriggered(bool isFirstPress = false) => _isFirstPress = isFirstPress;
}
public struct ReloadStarted : IEvent { 
    public readonly float _duration;
    public ReloadStarted(float duration) => _duration = duration;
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
    public BulletHitEnemy(CharacterDataManager target) { _target = target; }
}
public struct BulletHitPlayer : IEvent
{
    public readonly CharacterDataManager _target;
    public BulletHitPlayer(CharacterDataManager target) { _target = target; }
}
public struct MeleeHit : IEvent
{
    public readonly CharacterDataManager _target;
    public MeleeHit(CharacterDataManager target) { _target = target; }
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
    public readonly bool _isMelee;
    public WeaponSwitch(PlayerGunBehavior switchToWeapon, bool isMelee = false)
    {
        _switchToWeapon = switchToWeapon;
        _isMelee = isMelee;
    }
}
public struct DamageDealt : IEvent
{
    public readonly CharacterDataManager _target;
    public readonly float _amount;
    public readonly bool _isCrit;        // headshot (gun) hoặc crit roll (melee)
    public readonly bool _isHeadshot;    // chỉ gun
    public readonly float _multiflier;
    public DamageDealt(CharacterDataManager target, float amount, bool isCrit, bool isHeadshot, float multiplier = 1.0f)
    {
        _target = target; _amount = amount; _isCrit = isCrit; _isHeadshot = isHeadshot; _multiflier = multiplier;   
    }
}
public struct BulletAmmountChange : IEvent
{
    public readonly IBulletQuantitySource _source;
    public BulletAmmountChange(IBulletQuantitySource source) => _source = source;
}

// ---------------- Inventory ----------------
public struct InventoryChanged : IEvent
{
    public readonly Inventory _inventory;
    public readonly int _slotIndex;
    public InventoryChanged(Inventory inventory, int slotIndex) { _inventory = inventory; _slotIndex = slotIndex; }
}
/// <summary>Yêu cầu bật/tắt balo (phím Tab).</summary>
public struct ToggleInventoryRequest : IEvent { }
/// <summary>Yêu cầu đóng mọi panel inventory.</summary>
public struct CloseInventoryRequest : IEvent { }
/// <summary>Yêu cầu mở inventory bên ngoài (stash / xác enemy) ở panel phải.</summary>
public struct OpenExternalInventoryRequest : IEvent
{
    public readonly Inventory _inventory;
    public readonly string _title;
    public readonly Transform _source;      // vật chứa, dùng để kiểm tra khoảng cách tự đóng
    public readonly float _maxDistance;
    public OpenExternalInventoryRequest(Inventory inventory, string title, Transform source, float maxDistance)
    {
        _inventory = inventory; _title = title; _source = source; _maxDistance = maxDistance;
    }
}
/// <summary>Trạng thái đóng/mở inventory (true = đang mở). Dùng để khóa chiến đấu, đổi con trỏ.</summary>
public struct InventoryStateChanged : IEvent
{
    public readonly bool _isOpen;
    public InventoryStateChanged(bool isOpen) => _isOpen = isOpen;
}
public struct NoiseEmitted : IEvent
{
    public readonly Vector3 _position;
    public readonly float _radius;
    public readonly Domain _sourceDomain;

    public NoiseEmitted(Vector3 position, float radius, Domain sourceDomain)
    {
        _position = position; _radius = radius; _sourceDomain = sourceDomain;
    }

    /// <summary>Phát tiếng động. radius &lt;= 0 = im lặng.</summary>
    public static void Emit(Vector3 position, float radius, Domain domain = Domain.Player)
    {
        if (radius <= 0f) return;
        Bus<NoiseEmitted>.Raise(new NoiseEmitted(position, radius, domain));
    }
}
public struct BleedChanged : IEvent
{
    public readonly CharacterDataManager _character;
    public readonly int _stacks;        // 0 = hết chảy máu
    public BleedChanged(CharacterDataManager character, int stacks) { _character = character; _stacks = stacks; }
}
public struct Interacting : IEvent
{
    public readonly bool _isInteracting;
    public Interacting(bool isInteracting) => _isInteracting = isInteracting;
}
public struct ItemEquipped : IEvent
{
    public readonly ItemIdentifier _switchToItem;
    public ItemEquipped(ItemIdentifier item) => _switchToItem = item;
}