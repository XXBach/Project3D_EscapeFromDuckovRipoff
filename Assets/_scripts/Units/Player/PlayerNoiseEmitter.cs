using StarterAssets;
using UnityEngine;

[RequireComponent(typeof(CharacterController))]
public class PlayerNoiseEmitter : MonoBehaviour
{
    [SerializeField] private NoiseConfiguration _config;
    [SerializeField] private Domain _domain = Domain.Player;

    private CharacterController _controller;
    private StarterAssetsInputs _input;
    private float _nextFootstepTime;

    private void Awake()
    {
        _controller = GetComponent<CharacterController>();
        _input = GetComponent<StarterAssetsInputs>();
    }

    private void OnEnable()
    {
        Bus<Dodge>.OnEvent += HandleDodge;
        Bus<ReloadStarted>.OnEvent += HandleReload;
    }

    private void OnDisable()
    {
        Bus<Dodge>.OnEvent -= HandleDodge;
        Bus<ReloadStarted>.OnEvent -= HandleReload;
    }

    private void Update()
    {
        if (_config == null || Time.time < _nextFootstepTime) return;

        Vector3 v = _controller.velocity;
        v.y = 0f;
        if (v.magnitude < _config.MinSpeedToEmit) return;

        bool sprint = _input != null && _input.sprint;
        NoiseEmitted.Emit(transform.position, sprint ? _config.SprintRadius : _config.WalkRadius, _domain);
        _nextFootstepTime = Time.time + _config.FootstepInterval;
    }

    private void HandleDodge(Dodge e)
    {
        if (_config != null && e.IsInvincible)       // chỉ phát lúc bắt đầu lăn
            NoiseEmitted.Emit(transform.position, _config.DodgeRadius, _domain);
    }

    private void HandleReload(ReloadStarted e)
    {
        if (_config != null && e._duration > 0f)     // duration <= 0 là hủy reload
            NoiseEmitted.Emit(transform.position, _config.ReloadRadius, _domain);
    }
}