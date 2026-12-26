using UnityEngine;

public class WeaponView : MonoBehaviour
{
    [SerializeField] private Transform _leftGrip;
    [SerializeField] private Transform _muzzle;

    public Transform LeftGrip => _leftGrip;   // để trống = cầm 1 tay
    public Transform Muzzle => _muzzle;
}
