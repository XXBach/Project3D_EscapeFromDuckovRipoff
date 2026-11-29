using UnityEngine;

public class MeleeDamageDealer : MonoBehaviour
{
    [SerializeField] private LayerMask _hitableLayers;
    private bool _isAttacking;
    
    private void Awake()
    {
        _isAttacking = false;
    }
    public void HandleAttack(AttackTriggered attackArgs)
    {
        _isAttacking = attackArgs._isAttacking;
    }
    private void OnTriggerEnter(Collider other)
    {
        if (_isAttacking)
        {
            if (((1 << other.gameObject.layer) & _hitableLayers) == 0)
            {
                Bus<MeleeHit>.Raise(new MeleeHit(other.gameObject.GetComponent<CharacterDataManager>()));
            }
        }
    }
    private void OnEnable()
    {
        Bus<AttackTriggered>.OnEvent += HandleAttack;
    }
    private void OnDisable()
    {
        Bus<AttackTriggered>.OnEvent -= HandleAttack;
    }
}
