using UnityEngine;

/// <summary>
/// Gửi vị trí Player + thông số lỗ tròn cho mọi material dùng OccluderCutout.hlsl.
/// Gắn lên Player (PlayerCapsule, pivot ở chân).
/// </summary>
public class OccluderCutout : MonoBehaviour
{
    [Tooltip("Tâm lỗ so với pivot của Player (m), thường là ngang ngực")]
    [SerializeField] private float _centerHeight = 1f;
    [Tooltip("Bán kính lỗ (m), đo tại vị trí Player")]
    [SerializeField] private float _radius = 3f;
    [Tooltip("Độ rộng viền mờ (m)")]
    [SerializeField] private float _softness = 0.8f;
    [Tooltip("Giữ lại phần chân tường thấp hơn mức này (tính từ chân Player)")]
    [SerializeField] private float _keepBelowHeight = 0.3f;

    private static readonly int CenterId = Shader.PropertyToID("_CutoutCenter");
    private static readonly int ParamsId = Shader.PropertyToID("_CutoutParams");

    private void LateUpdate()
    {
        Shader.SetGlobalVector(CenterId, transform.position + Vector3.up * _centerHeight);
        Shader.SetGlobalVector(ParamsId, new Vector4(
            _radius, _softness, transform.position.y + _keepBelowHeight, 0f));
    }

    // Global shader không tự reset khi thoát Play, nên tắt lỗ bằng tay
    private void OnDisable() => Shader.SetGlobalVector(ParamsId, Vector4.zero);
}
