#ifndef OCCLUDER_CUTOUT_INCLUDED
#define OCCLUDER_CUTOUT_INCLUDED

// Biến global, do OccluderCutout.cs đặt
float4 _CutoutCenter;   // xyz = tâm lỗ (world)
float4 _CutoutParams;   // x = bán kính, y = viền mờ, z = độ cao giữ lại

void OccluderCutout_float(float3 PositionWS, float2 ScreenUV, out float Alpha, out float Threshold)
{
    Alpha = 1;
    Threshold = 0.5;

#ifndef SHADERGRAPH_PREVIEW
    // Không khoét trong pass đổ bóng: tường bị ẩn vẫn đổ bóng như cũ
    #if (SHADERPASS != SHADERPASS_SHADOWCASTER)
    // Dithering Bayer 4x4
    const float bayer[16] = {
         0,  8,  2, 10,
        12,  4, 14,  6,
         3, 11,  1,  9,
        15,  7, 13,  5 };
    uint2 p = uint2(ScreenUV * _ScreenParams.xy) % 4;
    Threshold = (bayer[p.y * 4 + p.x] + 0.5) / 16.0;

    float radius = _CutoutParams.x;
    if (radius <= 0 || PositionWS.y < _CutoutParams.z) return;

    float3 toCenter = _CutoutCenter.xyz - _WorldSpaceCameraPos;
    float centerDist = length(toCenter);
    float3 dir = toCenter / centerDist;

    float3 toFrag = PositionWS - _WorldSpaceCameraPos;
    float along = dot(toFrag, dir);
    if (along >= centerDist - 0.5) return;   // nằm sau / ngang Player thì giữ nguyên

    // Quy khoảng cách về mặt phẳng của Player để lỗ là hình tròn trên màn hình
    float dist = length(toFrag - dir * along) * centerDist / max(along, 0.01);
    Alpha = smoothstep(radius - max(_CutoutParams.y, 0.01), radius, dist);
    #endif
#endif
}
#endif
