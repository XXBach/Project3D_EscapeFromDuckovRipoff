using System;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine;
public class EnemyBehavior : MonoBehaviour
{
    [Header("Enemy Managers")]
    [SerializeField] private CharacterDataManager _enemyDataManager;
    [SerializeField] private NavMeshAgent _enemyNavMeshAgent;
    [SerializeField] private ILethality _enemyWeapon;

    [Header("Layers")]
    [SerializeField] private LayerMask _ground;
    [SerializeField] private LayerMask _player;
    [SerializeField] private LayerMask _obstacle;

    [Header("Patrolling Settings")]
    [SerializeField] private float _walkPointRange;
    private Vector3 _walkPoint;
    private bool _walkPointSet;

    [Header("Chasing Settings")]
    [SerializeField] private Transform _playerTransform;
    private float _chaseSpeed;

    [Header("Attacking Settings")]
    [SerializeField] private float _timeBetweenAttacks;
    private bool _alreadyAttacked;

    private EnemyState _currentEnemyState;
    private EnemyState _previousEnemyState;
    private float _enemySpeed;
    private float _enemyEyeSightRadius;
    private float _enemyAttackRange;
    private bool _playerInSightRange, _playerInAttackRange;



    private void Awake()
    {
        _enemySpeed = _enemyDataManager.GetCurrentSpeed();
        _currentEnemyState = EnemyState.Idle;
        _previousEnemyState = EnemyState.Idle;
        _enemyEyeSightRadius = _enemyDataManager.GetCurrentEyeSightRadius();
        _enemyAttackRange = _enemyWeapon.GetAttackRange();
        _playerInAttackRange = false;
        _playerInAttackRange = false;
        _alreadyAttacked = false;
        _chaseSpeed = _enemySpeed * 2.0f;
    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        _enemyNavMeshAgent.speed = _enemySpeed;
    }

    // Update is called once per frame
    void Update()
    {
        _playerInSightRange = Physics.CheckSphere(transform.position, _enemyEyeSightRadius, _player);
        _playerInAttackRange = Physics.CheckSphere(transform.position, _enemyAttackRange, _player);
        if(!_playerInSightRange && !_playerInAttackRange)
        {
            _currentEnemyState = EnemyState.Patrol;
        }
        else if (_playerInSightRange && !_playerInAttackRange)
        {
            _currentEnemyState = EnemyState.Chase;
        }
        else if (_playerInSightRange && _playerInAttackRange)
        {
            _currentEnemyState = EnemyState.Attack;
        }
        Patrolling();
        Chasing();
        Attacking();
    }
    private void StateAutoUpdate()
    {
        if (_currentEnemyState == EnemyState.Idle)
        {

        }
    }
    private void Patrolling()
    {
        if(_currentEnemyState != EnemyState.Patrol) return; 
        if(!_walkPointSet)
        {
            SearchWalkPoint();
        }
        else
        {
            _enemyNavMeshAgent.SetDestination(_walkPoint);
        }
        Vector3 distanceToWalkPoint = transform.position - _walkPoint;
        if(distanceToWalkPoint.magnitude < 1f)
        {
            _walkPointSet = false;
        }
    }
    private void SearchWalkPoint()
    {
        float randomZ =     Random.Range(-_walkPointRange, _walkPointRange);
        float randomX = Random.Range(-_walkPointRange, _walkPointRange);
        _walkPoint = new Vector3(transform.position.x + randomX, transform.position.y, transform.position.z + randomZ);
        if (Physics.Raycast(_walkPoint, -transform.up, 2f, _ground))
        {
            _walkPointSet = true;
        }
    }
    private void Chasing()
    {
        _enemyNavMeshAgent.SetDestination(_playerTransform.position);
    }
    private void Attacking()
    {
        _enemyNavMeshAgent.SetDestination(transform.position);
        transform.LookAt(_playerTransform);
        if (!_alreadyAttacked)
        {
            // Attack code here
            Debug.Log("Enemy Attacks Player");

            _alreadyAttacked = true;
            Invoke(nameof(ResetAttack), _timeBetweenAttacks);
        }
    }
    private void ResetAttack()
    {
        _alreadyAttacked = false;
    }
}
