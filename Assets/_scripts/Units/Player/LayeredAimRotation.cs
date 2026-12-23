using StarterAssets;
using UnityEngine;
using UnityEngine.Animations.Rigging;

[DefaultExecutionOrder(100)] // chạy sau ThirdPersonController
public class LayeredAimRotation : MonoBehaviour
{
    [Header("Giới hạn (độ)")]
    [SerializeField] private float _headMax = 40f;   // x
    [SerializeField] private float _spineMax = 50f;  // y
    [SerializeField] private float _legStep = 45f;   // z, nên <= x + y

    [Header("Tốc độ (độ/giây)")]
    [SerializeField] private float _headSpeed = 540f;
    [SerializeField] private float _spineSpeed = 360f;
    [SerializeField] private float _legSpeed = 270f;

    [Header("Constraints")]
    [SerializeField] private OverrideTransform[] _spineBones; // Spine, Spine1, Spine2
    [SerializeField] private OverrideTransform _neck;
    [SerializeField] private OverrideTransform _head;

    private ThirdPersonController _controller;
    private StarterAssetsInputs _input;
    private float _aimYaw, _legTargetYaw, _spineYaw, _headYaw;

    public Vector3 GunForward =>
        Quaternion.Euler(0f, transform.eulerAngles.y + _spineYaw, 0f) * Vector3.forward;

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
        float spineTarget = 0f, headTarget = 0f;

        if (_controller.MCState == PlayerState.Normal)
        {
            float delta = Mathf.DeltaAngle(_legTargetYaw, _aimYaw);
            float limit = _headMax + _spineMax;

            if (_input.move != Vector2.zero)
                _legTargetYaw = _aimYaw;
            else if (Mathf.Abs(delta) > limit)
                _legTargetYaw += Mathf.Sign(delta) * Mathf.Max(Mathf.Abs(delta) - limit, _legStep);

            float legYaw = Mathf.MoveTowardsAngle(transform.eulerAngles.y, _legTargetYaw, _legSpeed * Time.deltaTime);
            transform.rotation = Quaternion.Euler(0f, legYaw, 0f);

            float offset = Mathf.DeltaAngle(legYaw, _aimYaw);
            spineTarget = Mathf.Sign(offset) * Mathf.Clamp(Mathf.Abs(offset) - _headMax, 0f, _spineMax);
            headTarget = Mathf.Clamp(offset - spineTarget, -_headMax, _headMax);
        }
        else
        {
            _legTargetYaw = transform.eulerAngles.y; // lăn, mở túi, chết: trả thân về thẳng
        }

        _spineYaw = Mathf.MoveTowards(_spineYaw, spineTarget, _spineSpeed * Time.deltaTime);
        _headYaw = Mathf.MoveTowards(_headYaw, headTarget, _headSpeed * Time.deltaTime);

        foreach (var bone in _spineBones) SetYaw(bone, _spineYaw / _spineBones.Length);
        SetYaw(_neck, _headYaw * 0.4f);
        SetYaw(_head, _headYaw * 0.6f);
    }

    private static void SetYaw(OverrideTransform c, float yaw) =>
        c.data.rotation = new Vector3(0f, yaw, 0f);
}