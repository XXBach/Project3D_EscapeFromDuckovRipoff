using UnityEngine;
using System.Collections;
using System.Collections.Generic;
[System.Serializable]
public struct ViewCastInfo
{
    public bool Hit;
    public Vector3 Point;
    public float Distance;
    public float Angle;
    public ViewCastInfo(bool hit, Vector3 point, float distance, float angle)
    {
        Hit = hit;
        Point = point;
        Distance = distance;
        Angle = angle;
    }
}
public struct EdgeInfo
{
    public Vector3 PointA;
    public Vector3 PointB;
    public EdgeInfo(Vector3 pointA, Vector3 pointB)
    {
        PointA = pointA;
        PointB = pointB;
    }
}
public class FieldOfView : MonoBehaviour
{
    [SerializeField] private CharacterDataManager _mainChar;

    [SerializeField] private LayerMask targetMask;
    [SerializeField] private LayerMask obstacleMask;
    [SerializeField] private float MeshResolution;
    [SerializeField] private MeshFilter _meshFilter;
    [SerializeField] private int EdgeResolveIterations;
    [SerializeField] private float EdgeDstThreshold;
    private readonly Collider[] _visibleColliders = new Collider[64];
    private readonly HashSet<CharacterDataManager> _visibleTargets = new HashSet<CharacterDataManager>();
    private Mesh _viewMesh;
    [Tooltip("Để trống thì xoay theo transform")]
    [SerializeField] private LayeredAimRotation _aimRotation;

    private float ViewYaw => _aimRotation != null ? _aimRotation.ViewYaw : transform.eulerAngles.y;
    private Vector3 ViewForward => DirectionFromAngle(ViewYaw, true);

    public LayerMask TargetMask
    {
        get { return this.targetMask; }
    }
    public LayerMask ObstacleMask
    {
        get { return this.obstacleMask; }
    }
    public float MeshResolutionValue
    {
        get { return this.MeshResolution; }
    }
    public MeshFilter MeshFilter
    {
        get { return this._meshFilter; }
    }
    public CharacterDataManager MainChar
    {
        get { return this._mainChar; }
    }
    public Mesh ViewMesh
    {
        get { return this._viewMesh; }
    }
    public Collider[] VisibleColliders => _visibleColliders;
    public IReadOnlyCollection<CharacterDataManager> VisibleTargets => _visibleTargets;

    private void Start()
    {
        _viewMesh = new Mesh();
        ViewMesh.name = "View Mesh";
        _meshFilter.mesh = ViewMesh;
        StartCoroutine(nameof(FindTargetWithDelay), 0.2f);

    }
    public IEnumerator FindTargetWithDelay(float delay)
    {
        while (true)
        {
            yield return new WaitForSeconds(delay);
            FindVisibleTargets();
        }
    }
    private void FindVisibleTargets()
    {
        _visibleTargets.Clear();

        float radius = _mainChar.GetCurrentEyeSightRadius();
        float halfAngle = _mainChar.GetCurrentEyeSightViewAngle() * 0.5f;

        int count = Physics.OverlapSphereNonAlloc(
            transform.position, radius, _visibleColliders, targetMask, QueryTriggerInteraction.Ignore);

        for (int i = 0; i < count; i++)
        {
            // Quy collider con về "chủ" duy nhất
            var target = _visibleColliders[i].GetComponentInParent<CharacterDataManager>();
            if (target == null || target == _mainChar) continue;
            if (_visibleTargets.Contains(target)) continue;          // đã có rồi -> bỏ qua 4-5 collider còn lại

            Vector3 dir = (target.transform.position - transform.position);
            dir.y = 0f;

            if (Vector3.Angle(DirectionFromAngle(ViewYaw, true), dir) > halfAngle) continue;
            if (Physics.Raycast(transform.position, dir.normalized, dir.magnitude, obstacleMask)) continue;

            _visibleTargets.Add(target);                             // HashSet tự chặn trùng
        }
    }
    public Vector3 DirectionFromAngle(float angleInDegrees, bool isGlobal)
    {
        if (!isGlobal) angleInDegrees += ViewYaw;
        return new Vector3(Mathf.Sin(angleInDegrees * Mathf.Deg2Rad), 0, Mathf.Cos(angleInDegrees * Mathf.Deg2Rad));
    }
    private void OnDrawGizmos()
    {
        if (_mainChar == null || _mainChar.BaseStats == null) return;

        float radius, angle;
        if (Application.isPlaying)
        {
            radius = _mainChar.GetCurrentEyeSightRadius();
            angle = _mainChar.GetCurrentEyeSightViewAngle();
        }
        else
        {
            radius = _mainChar.BaseStats.BaseEyeSightRadius;
            angle = _mainChar.BaseStats.BaseEyeSightViewAngle;
        }

        float yaw = ViewYaw;
        Vector3 left = DirectionFromAngle(yaw - angle / 2f, true);
        Vector3 right = DirectionFromAngle(yaw + angle / 2f, true);

        Gizmos.color = Color.white;
        Gizmos.DrawLine(transform.position, transform.position + left * radius);
        Gizmos.DrawLine(transform.position, transform.position + right * radius);
        Gizmos.color = Color.red;
        foreach (CharacterDataManager target in _visibleTargets)
        {
            if (target == null) continue;   // địch có thể vừa bị Destroy
            Gizmos.DrawLine(transform.position, target.transform.position);
        }
    }
    private void LateUpdate()
    {
        DrawFOV();
    }
    public void DrawFOV()
    {
        float viewAngle = _mainChar.GetCurrentEyeSightViewAngle();
        float halfAngle = viewAngle * 0.5f;
        int rayCounts = Mathf.Max(1, Mathf.RoundToInt(viewAngle * MeshResolution));
        float rayAngleSize = viewAngle / rayCounts;
        List<Vector3> viewPoints = new List<Vector3>();
        ViewCastInfo oldViewCast = new ViewCastInfo();
        for (int i = 0; i <= rayCounts; i++)
        {
            float angle = ViewYaw - halfAngle + rayAngleSize * i;
            ViewCastInfo viewCastInfo = ViewCast(angle);

            if (i > 0)
            {
                bool edgeDstThresholdExceeded = Mathf.Abs(oldViewCast.Distance - viewCastInfo.Distance) > EdgeDstThreshold;
                if (oldViewCast.Hit != viewCastInfo.Hit || (oldViewCast.Hit && viewCastInfo.Hit && edgeDstThresholdExceeded))
                {
                    EdgeInfo edge = FindEdge(oldViewCast, viewCastInfo);
                    if (edge.PointA != Vector3.zero)
                    {
                        viewPoints.Add(edge.PointA);
                    }
                    if (edge.PointB != Vector3.zero)
                    {
                        viewPoints.Add(edge.PointB);
                    }
                }
            }

            viewPoints.Add(viewCastInfo.Point);
            oldViewCast = viewCastInfo;
        }

        int vertexCount = viewPoints.Count + 1;
        Vector3[] vertices = new Vector3[vertexCount];
        int[] triangles = new int[(vertexCount - 2) * 3];

        vertices[0] = Vector3.zero;
        for (int i = 0; i < vertexCount - 1; i++)
        {
            vertices[i + 1] = transform.InverseTransformPoint(viewPoints[i]);
            if (i < vertexCount - 2)
            {
                triangles[i * 3] = 0;
                triangles[i * 3 + 1] = i + 1;
                triangles[i * 3 + 2] = i + 2;
            }
        }

        _viewMesh.Clear();
        _viewMesh.vertices = vertices;
        _viewMesh.triangles = triangles;
        _viewMesh.RecalculateNormals();
    }

    public ViewCastInfo ViewCast(float globalAngle)
    {
        Vector3 dir = DirectionFromAngle(globalAngle, true);
        if (Physics.Raycast(transform.position, dir, out RaycastHit hit, _mainChar.GetCurrentEyeSightRadius(), obstacleMask))
        {
            return new ViewCastInfo(true, hit.point, hit.distance, globalAngle);
        }
        else
        {
            return new ViewCastInfo(false, transform.position + dir * _mainChar.GetCurrentEyeSightRadius(), _mainChar.GetCurrentEyeSightRadius(), globalAngle);
        }
    }
    public EdgeInfo FindEdge(ViewCastInfo minViewCast, ViewCastInfo maxViewCast)
    {
        float minAngle = minViewCast.Angle;
        float maxAngle = maxViewCast.Angle;
        Vector3 minPoint = Vector3.zero;
        Vector3 maxPoint = Vector3.zero;
        for (int i = 0; i < EdgeResolveIterations; i++)
        {
            float angle = (minAngle + maxAngle) / 2;
            ViewCastInfo newViewCast = ViewCast(angle);
            bool edgeDstThresholdExceeded = Mathf.Abs(minViewCast.Distance - newViewCast.Distance) > EdgeDstThreshold;
            if (newViewCast.Hit == minViewCast.Hit && !edgeDstThresholdExceeded)
            {
                minAngle = angle;
                minPoint = newViewCast.Point;
            }
            else
            {
                maxAngle = angle;
                maxPoint = newViewCast.Point;
            }
        }
        return new EdgeInfo(minPoint, maxPoint);
    }
}
