using UnityEngine;

[CreateAssetMenu(fileName = "CharacterBaseStats", menuName = "Scriptable Objects/CharacterBaseStats")]
public class CharacterBaseStats : ScriptableObject
{
    [Header("Character's Base Stats")]
    [SerializeField] private float _maxHealth;
    [SerializeField] private float _baseSpeed;
    [SerializeField] private float _maxWeight;
    [SerializeField] private float _baseHungryness;
    [SerializeField] private float _baseThirstyness;

    [Header("FOV config")]
    [SerializeField] private float _baseEyeSightRadius;
    [SerializeField] private float _baseEyeSightViewAngle;

    public float MaxHealth {
        get { return _maxHealth; }     
    }
    public float BaseSpeed
    {
        get { return _baseSpeed; }
    }
    public float Hungryness
    {
        get { return _baseHungryness; }
    }
    public float Thirstyness
    {
        get { return _baseThirstyness; }
    }
    public float MaxWeight
    {
        get { return _maxWeight; }
    }
    public float BaseEyeSightRadius
    {
        get { return _baseEyeSightRadius; }
    }
    public float BaseEyeSightViewAngle
    {
        get { return _baseEyeSightViewAngle; }
    }
}
