using System.Collections.Generic;
using UnityEngine;

public class MeleeDamageDealer : MonoBehaviour
{
    [SerializeField] private LayerMask _hitableLayers;
    [SerializeField] private Domain _ownerDomain = Domain.Player;

    private Collider _collider;
    private readonly HashSet<CharacterDataManager> _hitThisSwing = new HashSet<CharacterDataManager>();

    private void Awake()
    {
        _collider = GetComponent<Collider>();
        _collider.isTrigger = true;
        _collider.enabled = false;           // chỉ bật khi đang vung
    }

    public void BeginSwing()
    {
        _hitThisSwing.Clear();
        _collider.enabled = true;            // bật lại → Enter được gọi lại cho vật đang chồng lấn
    }

    public void EndSwing()
    {
        _collider.enabled = false;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (((1 << other.gameObject.layer) & _hitableLayers) == 0) return;   // đúng chiều: không thuộc layer thì bỏ qua

        var target = other.GetComponentInParent<CharacterDataManager>();
        if (target == null) return;
        if (target.GetDomain() == _ownerDomain) return;                      // không đánh phe mình
        if (!_hitThisSwing.Add(target)) return;                              // 1 cú vung chỉ trúng 1 lần/mục tiêu

        Bus<MeleeHit>.Raise(new MeleeHit(target));
    }
}