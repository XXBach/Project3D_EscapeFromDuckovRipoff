using StarterAssets;
using UnityEngine;
using UnityEngine.Animations.Rigging;

[DefaultExecutionOrder(100)] // chạy sau ThirdPersonController
public class LayeredAimRotation : MonoBehaviour
{
    [Header("Giới hạn (độ)")]
    [SerializeField] private float _upperMax = 70f; // thân trên xoay tối đa so với chân
    [SerializeField] private float _legStep = 45f;  // bước xoay chân, nên <= _upperMax
    [SerializeField] private float _gunYawOffset; // chỉnh khi Play

    [Header("Tốc độ (độ/giây)")]
    [SerializeField] private float _upperSpeed = 360f;
    [SerializeField] private float _legSpeed = 270f;

    [Header("Constraints")]
    [SerializeField] private OverrideTransform[] _spineBones; // Spine, Spine1, Spine2



    private ThirdPersonController _controller;
    private StarterAssetsInputs _input;
    private float _aimYaw, _legTargetYaw, _upperYaw;

    public Vector3 GunForward =>
        Quaternion.Euler(0f, transform.eulerAngles.y + _upperYaw, 0f) * Vector3.forward;

    public float UpperYaw => _upperYaw;                              // góc lệch so với chân
    public float ViewYaw => transform.eulerAngles.y + _upperYaw;     // góc nhìn trong world

    private void Awake()
    {
        _controller = GetComponent<ThirdPersonController>();
        _input = GetComponent<StarterAssetsInputs>();
        _aimYaw = _legTargetYaw = transform.eulerAngles.y;
    }

    public void SetAim(Vector3 direction) =>
        _aimYaw = Mathf.Atan2(direction.x, direction.z) * Mathf.Rad2Deg;

    private void Update()
    {
        float upperTarget = 0f;

        if (_controller.MCState == PlayerState.Normal)
        {
            float delta = Mathf.DeltaAngle(_legTargetYaw, _aimYaw);

            if (_input.move != Vector2.zero)
                _legTargetYaw = _aimYaw;
            else if (Mathf.Abs(delta) > _upperMax)
                _legTargetYaw += Mathf.Sign(delta) * Mathf.Max(Mathf.Abs(delta) - _upperMax, _legStep);

            float legYaw = Mathf.MoveTowardsAngle(transform.eulerAngles.y, _legTargetYaw, _legSpeed * Time.deltaTime);
            transform.rotation = Quaternion.Euler(0f, legYaw, 0f);

            upperTarget = Mathf.Clamp(Mathf.DeltaAngle(legYaw, _aimYaw), -_upperMax, _upperMax);
        }
        else
        {
            _legTargetYaw = transform.eulerAngles.y; // lăn, mở túi, chết: trả thân về thẳng
        }

        _upperYaw = Mathf.MoveTowards(_upperYaw, upperTarget, _upperSpeed * Time.deltaTime);

        float offset = _controller.MCState == PlayerState.Normal ? _gunYawOffset : 0f;
        foreach (var bone in _spineBones) SetYaw(bone, (_upperYaw + offset) / _spineBones.Length);
    }

    private static void SetYaw(OverrideTransform c, float yaw) =>
        c.data.rotation = new Vector3(0f, yaw, 0f);
}