using UnityEngine;

[CreateAssetMenu(fileName = "NoiseConfiguration", menuName = "Scriptable Objects/NoiseConfiguration")]
public class NoiseConfiguration : ScriptableObject
{
    [Header("Bán kính tiếng động (m)")]
    [SerializeField] private float _walkRadius = 4f;
    [SerializeField] private float _sprintRadius = 9f;
    [SerializeField] private float _dodgeRadius = 6f;
    [SerializeField] private float _reloadRadius = 5f;

    [Header("Bước chân")]
    [SerializeField] private float _footstepInterval = 0.45f;
    [Tooltip("Đứng yên / đi quá chậm thì không phát tiếng")]
    [SerializeField] private float _minSpeedToEmit = 0.5f;

    public float WalkRadius => _walkRadius;
    public float SprintRadius => _sprintRadius;
    public float DodgeRadius => _dodgeRadius;
    public float ReloadRadius => _reloadRadius;
    public float FootstepInterval => _footstepInterval;
    public float MinSpeedToEmit => _minSpeedToEmit;
}
