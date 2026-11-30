using Unity.AppUI.UI;
using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using UnityEditor;
public class FieldOfView : MonoBehaviour
{
    [SerializeField] private CharacterDataManager _mainChar;

    [SerializeField] private LayerMask targetMask;
    [SerializeField] private LayerMask obstacleMask;

    public List<Transform> _visibleTarget = new List<Transform>();
    public CharacterDataManager MainChar
    {
        get { return this._mainChar; }
    }
    private void Start()
    {
        StartCoroutine(nameof(FindTargetWithDelay), 0.2f);
    }
    public IEnumerator FindTargetWithDelay(float delay)
    {
        while (true)
        {
            yield return new WaitForSeconds(delay);
            FindVisibleTarget();
        }
    }
    public void FindVisibleTarget()
    {
        _visibleTarget.Clear();
        float radius = _mainChar.GetCurrentEyeSightRadius();
        float angle = _mainChar.GetCurrentEyeSightViewAngle();
        Collider[] targetInViewRadius = Physics.OverlapSphere(transform.position, radius, targetMask);
        for(int i = 0; i < targetInViewRadius.Length; i++)
        {
            Transform target = targetInViewRadius[i].transform;
            Vector3 directionToTarget = (target.position - transform.position).normalized;
            if(Vector3.Angle(transform.forward, directionToTarget) < angle / 2)
            {
                float distanceToTarget = Vector3.Distance(transform.position, target.position);
                if(!Physics.Raycast(transform.position, directionToTarget, distanceToTarget, obstacleMask))
                {
                    _visibleTarget.Add(target);
                }
            }
        }
    }
    public Vector3 DirectionFromAngle(float angleInDegrees, bool isGlobal)
    {
        if (!isGlobal) angleInDegrees += transform.eulerAngles.y;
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

        float yaw = transform.eulerAngles.y;
        Vector3 left = DirectionFromAngle(yaw - angle / 2f, true);
        Vector3 right = DirectionFromAngle(yaw + angle / 2f, true);

        Gizmos.color = Color.white;
        Gizmos.DrawLine(transform.position, transform.position + left * radius);
        Gizmos.DrawLine(transform.position, transform.position + right * radius);

        foreach(Transform visibleTargetTransform in _visibleTarget)
        {
            Gizmos.DrawLine(transform.position, visibleTargetTransform.position);
        }
    }
}
