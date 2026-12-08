using UnityEngine;
using UnityEngine.AI;

/// <summary>
/// AI Enemy: Patrol -> Chase (thấy / nghe thấy Player) -> Attack. Chase quá xa nhà -> Return (về nhà, bỏ qua aggro).
/// Return quá xa / quá lâu -> teleport về nhà.
/// Yêu cầu: NavMeshAgent nằm TRÊN CÙNG GameObject với script này.
/// </summary>
public class EnemyBehavior : MonoBehaviour
{
    [Header("Enemy Managers")]
    [SerializeField] private CharacterDataManager _enemyDataManager;
    [SerializeField] private NavMeshAgent _enemyNavMeshAgent;
    [Tooltip("Kéo EnemyMeleeBehavior hoặc EnemyGunBehavior (script implement IEnemyWeapon) vào đây. Để trống sẽ tự tìm trong object con")]
    [SerializeField] private MonoBehaviour _enemyWeaponBehaviour;
    [Tooltip("Vị trí mắt, dùng để bắn tia kiểm tra tầm nhìn. Để trống sẽ dùng vị trí enemy")]
    [SerializeField] private Transform _eyes;

    [Header("AI Configuration (SO)")]
    [Tooltip("Nghe, đi tuần, leash. Để trống sẽ dùng giá trị mặc định")]
    [SerializeField] private EnemyAIConfiguration _aiConfig;

    [Header("Layers")]
    [SerializeField] private LayerMask _ground;
    [SerializeField] private LayerMask _obstacle;

    [Header("Patrolling Settings")]
    [Tooltip("Đứng nghỉ bao lâu (giây) khi tới điểm tuần tra")]
    [SerializeField] private float _patrolWaitTime = 1f;

    [Header("Detection Settings")]
    [SerializeField] private CharacterDataManager _player;
    [SerializeField] private float _closeSenseRadius = 2.5f;
    [SerializeField] private float _chaseRadiusMultiplier = 1.5f;
    [SerializeField] private float _loseSightDelay = 3f;
    [SerializeField] private float _aimHeight = 1f;

    [Header("Chasing Settings")]
    [SerializeField] private float _chaseSpeedMultiplier = 2f;

    [Header("Attacking Settings")]
    [SerializeField] private float _attackReactionDelay = 0.4f;
    [SerializeField] private float _turnSpeed = 540f;
    [SerializeField] private float _attackAngleTolerance = 15f;

    [Header("Debug (chỉ để xem khi đang Play)")]
    [SerializeField] private EnemyState _currentEnemyState = EnemyState.Idle;

    private EnemyState _previousEnemyState = EnemyState.Idle;
    private IEnemyWeapon _enemyWeapon;
    private bool _isActive = true;

    // Home / Leash
    private Vector3 _homePosition;
    private float _returnTimer;

    // Patrol
    private Vector3 _walkPoint;
    private bool _walkPointSet;
    private float _patrolWaitTimer;

    // Detection
    private bool _playerInSightRange, _playerInAttackRange;
    private Vector3 _lastKnownPlayerPosition;
    private float _loseSightTimer;
    private float _nextFindPlayerTime;

    // Attack
    private float _nextAttackTime;

    public EnemyState CurrentState => _currentEnemyState;
    private Vector3 EyePosition => _eyes != null ? _eyes.position : transform.position;

    // ------------------------------------------------------------------ Unity messages
    private void Awake()
    {
        if (_enemyDataManager == null) _enemyDataManager = GetComponent<CharacterDataManager>();
        if (_enemyNavMeshAgent == null) _enemyNavMeshAgent = GetComponent<NavMeshAgent>();

        if (_enemyWeaponBehaviour != null) _enemyWeapon = _enemyWeaponBehaviour as IEnemyWeapon;
        if (_enemyWeapon == null) _enemyWeapon = GetComponentInChildren<IEnemyWeapon>(true);

        if (_enemyDataManager == null || _enemyNavMeshAgent == null || _enemyWeapon == null)
        {
            Debug.LogError("EnemyBehavior: thiếu CharacterDataManager, NavMeshAgent hoặc vũ khí (IEnemyWeapon). Script bị tắt.", this);
            enabled = false;
            return;
        }

        if (_aiConfig == null)
        {
            Debug.LogWarning("EnemyBehavior: chưa gán EnemyAIConfiguration, dùng giá trị mặc định.", this);
            _aiConfig = ScriptableObject.CreateInstance<EnemyAIConfiguration>();
        }

        if (_enemyNavMeshAgent.transform != transform)
        {
            Debug.LogWarning("EnemyBehavior: NavMeshAgent đang nằm ở object con. Hãy chuyển lên cùng object với EnemyBehavior.", this);
        }

        _homePosition = transform.position;
        _currentEnemyState = EnemyState.Idle;
        _previousEnemyState = EnemyState.Idle;
        _isActive = true;
    }

    private void Start()
    {
        // Ép điểm nhà vào NavMesh để chắc chắn đi về / teleport về được
        if (NavMesh.SamplePosition(transform.position, out NavMeshHit hit, 2f, NavMesh.AllAreas))
            _homePosition = hit.position;
        TryFindPlayer();
    }

    private void OnEnable()
    {
        Bus<GameOver>.OnEvent += HandleGameOver;
        Bus<CharacterDied>.OnEvent += HandleCharacterDied;
        Bus<NoiseEmitted>.OnEvent += HandleNoise;
    }

    private void OnDisable()
    {
        Bus<GameOver>.OnEvent -= HandleGameOver;
        Bus<CharacterDied>.OnEvent -= HandleCharacterDied;
        Bus<NoiseEmitted>.OnEvent -= HandleNoise;
    }

    private void Update()
    {
        if (!_isActive) return;

        if (_player == null) TryFindPlayer();
        if (!_enemyNavMeshAgent.isOnNavMesh) return;

        // Đang quay về: bỏ qua cảm biến, không bị aggro lại (chống cheese)
        if (_currentEnemyState == EnemyState.Return)
        {
            UpdateAgentSpeed();
            Returning();
            return;
        }

        UpdateSensors();
        UpdateLeash();
        UpdateState();
        UpdateAgentSpeed();

        switch (_currentEnemyState)
        {
            case EnemyState.Patrol: Patrolling(); break;
            case EnemyState.Chase: Chasing(); break;
            case EnemyState.Attack: Attacking(); break;
        }
    }

    // ------------------------------------------------------------------ Hearing
    private void HandleNoise(NoiseEmitted noise)
    {
        if (!_isActive || _enemyDataManager == null) return;
        //if (noise._sourceDomain == _enemyDataManager.GetDomain()) return;          // không nghe phe mình
        if (_currentEnemyState == EnemyState.Return || _currentEnemyState == EnemyState.Attack) return;

        // Tiếng động nằm ngoài vùng được phép đuổi -> bỏ qua (tránh chạy ra rồi quay về ngay)
        Vector3 fromHome = noise._position - _homePosition;
        fromHome.y = 0f;
        if (fromHome.magnitude > _aiConfig.SoftLeashRadius) return;

        // Hai "vùng ảo" chạm nhau: bán kính phát + bán kính nghe
        Vector3 toNoise = noise._position - transform.position;
        toNoise.y = 0f;
        float dist = toNoise.magnitude;
        float maxReach = noise._radius + _aiConfig.HearingRadius;
        if (dist > maxReach) return;

        // Có tường chắn thì tiếng nhỏ đi
        bool blocked = Physics.Linecast(EyePosition, noise._position + Vector3.up * _aimHeight, _obstacle, QueryTriggerInteraction.Ignore);
        if (blocked && dist > noise._radius * _aiConfig.WallMuffle + _aiConfig.HearingRadius) return;

        // Tái dùng cơ chế "mất dấu": chạy tới nơi phát ra tiếng, thấy Player thì tự đuổi tiếp
        if (!_playerInSightRange) _lastKnownPlayerPosition = noise._position;
        _loseSightTimer = _loseSightDelay;
    }

    // ------------------------------------------------------------------ Sensors & State
    private void UpdateSensors()
    {
        _playerInSightRange = false;
        _playerInAttackRange = false;
        if (_player == null) return;

        Vector3 toPlayer = _player.transform.position - transform.position;
        toPlayer.y = 0f;
        float distance = toPlayer.magnitude;

        bool alerted = _currentEnemyState == EnemyState.Chase || _currentEnemyState == EnemyState.Attack;

        float radius = _enemyDataManager.GetCurrentEyeSightRadius();
        if (alerted) radius *= _chaseRadiusMultiplier;
        if (distance > radius) return;

        if (!alerted && distance > _closeSenseRadius)
        {
            float halfAngle = _enemyDataManager.GetCurrentEyeSightViewAngle() * 0.5f;
            if (Vector3.Angle(transform.forward, toPlayer) > halfAngle) return;
        }

        if (!HasLineOfSight()) return;

        _playerInSightRange = true;

        float attackRange = _enemyWeapon.GetAttackRange();
        if (_currentEnemyState == EnemyState.Attack) attackRange *= 1.15f;
        _playerInAttackRange = distance <= attackRange;
    }

    private bool HasLineOfSight()
    {
        Vector3 from = EyePosition;
        Vector3 to = _player.transform.position + Vector3.up * _aimHeight;
        return !Physics.Linecast(from, to, _obstacle, QueryTriggerInteraction.Ignore);
    }

    private void UpdateState()
    {
        if (_currentEnemyState == EnemyState.Return) return;   // vừa bị UpdateLeash chuyển sang Return

        if (_playerInSightRange)
        {
            _lastKnownPlayerPosition = _player.transform.position;
            _loseSightTimer = _loseSightDelay;
        }
        else if (_loseSightTimer > 0f)
        {
            _loseSightTimer -= Time.deltaTime;
        }

        EnemyState next;
        if (_playerInAttackRange) next = EnemyState.Attack;
        else if (_playerInSightRange || _loseSightTimer > 0f) next = EnemyState.Chase;
        else next = EnemyState.Patrol;

        if (next != _currentEnemyState) ChangeState(next);
    }

    private void ChangeState(EnemyState next)
    {
        _previousEnemyState = _currentEnemyState;
        _currentEnemyState = next;

        switch (next)
        {
            case EnemyState.Patrol:
                _walkPointSet = false;
                _patrolWaitTimer = 0f;
                _enemyNavMeshAgent.stoppingDistance = 0.2f;
                _enemyNavMeshAgent.updateRotation = true;
                break;

            case EnemyState.Chase:
                _enemyNavMeshAgent.updateRotation = true;
                break;

            case EnemyState.Attack:
                _nextAttackTime = Time.time + _attackReactionDelay;
                StopMoving();
                _enemyNavMeshAgent.updateRotation = false;
                break;

            case EnemyState.Return:
                _returnTimer = 0f;
                _loseSightTimer = 0f;
                _playerInSightRange = false;
                _playerInAttackRange = false;
                _walkPointSet = false;
                _enemyNavMeshAgent.stoppingDistance = 0.2f;
                _enemyNavMeshAgent.updateRotation = true;
                _enemyNavMeshAgent.SetDestination(_homePosition);
                break;
        }
    }

    private void UpdateAgentSpeed()
    {
        float baseSpeed = _enemyDataManager.GetCurrentSpeed();
        switch (_currentEnemyState)
        {
            case EnemyState.Chase: _enemyNavMeshAgent.speed = baseSpeed * _chaseSpeedMultiplier; break;
            case EnemyState.Return: _enemyNavMeshAgent.speed = baseSpeed * _aiConfig.ReturnSpeedMultiplier; break;
            default: _enemyNavMeshAgent.speed = baseSpeed; break;
        }
    }

    // ------------------------------------------------------------------ Leash / Return
    private float DistanceToHome()
    {
        Vector3 d = transform.position - _homePosition;
        d.y = 0f;
        return d.magnitude;
    }

    // Đang đuổi / đánh mà ra khỏi (Patrol Radius + offset A) -> bỏ cuộc, quay về
    private void UpdateLeash()
    {
        if (_currentEnemyState != EnemyState.Chase && _currentEnemyState != EnemyState.Attack) return;
        if (DistanceToHome() > _aiConfig.SoftLeashRadius) ChangeState(EnemyState.Return);
    }

    private void Returning()
    {
        _returnTimer += Time.deltaTime;
        float home = DistanceToHome();

        // Lưới an toàn: bị kéo quá xa (Patrol + A + B) hoặc về quá lâu (kẹt đường) -> teleport
        if (home > _aiConfig.HardLeashRadius || _returnTimer > _aiConfig.MaxReturnTime)
        {
            TeleportHome();
            return;
        }

        if (home <= _aiConfig.ArriveRadius)
        {
            FinishReturn();
            return;
        }

        // Đường bị hủy / chưa hoàn chỉnh thì đặt lại đích
        if (!_enemyNavMeshAgent.pathPending && _enemyNavMeshAgent.pathStatus != NavMeshPathStatus.PathComplete)
            _enemyNavMeshAgent.SetDestination(_homePosition);
    }

    private void TeleportHome()
    {
        _enemyNavMeshAgent.ResetPath();
        _enemyNavMeshAgent.Warp(_homePosition);
        FinishReturn();
    }

    private void FinishReturn()
    {
        StopMoving();
        if (_aiConfig.HealOnReturn) _enemyDataManager.HealthChange(_enemyDataManager.GetMaxHealth(), false);
        ChangeState(EnemyState.Patrol);
    }

    // ------------------------------------------------------------------ Patrol
    private void Patrolling()
    {
        if (!_walkPointSet)
        {
            if (_patrolWaitTimer > 0f)
            {
                _patrolWaitTimer -= Time.deltaTime;
                return;
            }
            SearchWalkPoint();
            return;
        }

        Vector3 distanceToWalkPoint = transform.position - _walkPoint;
        distanceToWalkPoint.y = 0f;
        bool reached = distanceToWalkPoint.magnitude < 1f;
        bool unreachable = !_enemyNavMeshAgent.pathPending && _enemyNavMeshAgent.pathStatus != NavMeshPathStatus.PathComplete;

        if (reached || unreachable)
        {
            _walkPointSet = false;
            _patrolWaitTimer = _patrolWaitTime;
        }
    }

    // Điểm tuần tra luôn nằm trong vòng tròn bán kính PatrolRadius quanh ĐIỂM NHÀ (không phải quanh vị trí hiện tại)
    private void SearchWalkPoint()
    {
        Vector2 r = Random.insideUnitCircle * _aiConfig.PatrolRadius;
        Vector3 candidate = new Vector3(_homePosition.x + r.x, transform.position.y, _homePosition.z + r.y);

        if (!Physics.Raycast(candidate, Vector3.down, 2f, _ground)) return;
        if (!NavMesh.SamplePosition(candidate, out NavMeshHit hit, 2f, NavMesh.AllAreas)) return;

        _walkPoint = hit.position;
        _walkPointSet = true;
        _enemyNavMeshAgent.SetDestination(_walkPoint);
    }

    // ------------------------------------------------------------------ Chase
    private void Chasing()
    {
        if (_playerInSightRange)
        {
            _enemyNavMeshAgent.stoppingDistance = _enemyWeapon.GetAttackRange() * 0.8f;
            _enemyNavMeshAgent.SetDestination(_player.transform.position);
        }
        else
        {
            // Mất dấu / nghe tiếng động: chạy tới vị trí cuối cùng biết được
            _enemyNavMeshAgent.stoppingDistance = 0.5f;
            _enemyNavMeshAgent.SetDestination(_lastKnownPlayerPosition);
        }
    }

    // ------------------------------------------------------------------ Attack
    private void Attacking()
    {
        if (_player == null) return;

        Vector3 playerPos = _player.transform.position;
        FaceTarget(playerPos);

        if (Time.time < _nextAttackTime) return;
        if (!_enemyWeapon.CanAttack) return;

        Vector3 toPlayer = playerPos - transform.position;
        toPlayer.y = 0f;
        if (Vector3.Angle(transform.forward, toPlayer) > _attackAngleTolerance) return;

        Vector3 aimPoint = playerPos + Vector3.up * _aimHeight;
        _enemyWeapon.Attack(_player, aimPoint);
    }

    private void FaceTarget(Vector3 targetPosition)
    {
        Vector3 dir = targetPosition - transform.position;
        dir.y = 0f;
        if (dir.sqrMagnitude < 0.0001f) return;

        Quaternion look = Quaternion.LookRotation(dir);
        transform.rotation = Quaternion.RotateTowards(transform.rotation, look, _turnSpeed * Time.deltaTime);
    }

    private void StopMoving()
    {
        if (!_enemyNavMeshAgent.isOnNavMesh) return;
        _enemyNavMeshAgent.ResetPath();
        _enemyNavMeshAgent.velocity = Vector3.zero;
    }

    // ------------------------------------------------------------------ Helpers & events
    private void TryFindPlayer()
    {
        if (Time.time < _nextFindPlayerTime) return;
        _nextFindPlayerTime = Time.time + 1f;

        CharacterDataManager[] all = FindObjectsByType<CharacterDataManager>(FindObjectsSortMode.None);
        for (int i = 0; i < all.Length; i++)
        {
            if (all[i].GetDomain() == Domain.Player)
            {
                _player = all[i];
                return;
            }
        }
    }

    private void HandleGameOver(GameOver args)
    {
        _isActive = false;
        _currentEnemyState = EnemyState.Idle;
        if (_enemyWeapon != null) _enemyWeapon.Cancel();
        if (_enemyNavMeshAgent != null) StopMoving();
    }

    private void HandleCharacterDied(CharacterDied args)
    {
        if (args._character != _enemyDataManager) return;

        _isActive = false;
        _currentEnemyState = EnemyState.Dead;
        if (_enemyWeapon != null) _enemyWeapon.Cancel();
    }

    private void OnDrawGizmosSelected()
    {
        CharacterDataManager data = _enemyDataManager != null ? _enemyDataManager : GetComponent<CharacterDataManager>();
        if (data == null) return;

        float radius, angle;
        if (Application.isPlaying)
        {
            radius = data.GetCurrentEyeSightRadius();
            angle = data.GetCurrentEyeSightViewAngle();
        }
        else if (data.BaseStats != null)
        {
            radius = data.BaseStats.BaseEyeSightRadius;
            angle = data.BaseStats.BaseEyeSightViewAngle;
        }
        else return;

        Vector3 pos = transform.position;

        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(pos, radius);
        Vector3 left = Quaternion.Euler(0f, -angle * 0.5f, 0f) * transform.forward;
        Vector3 right = Quaternion.Euler(0f, angle * 0.5f, 0f) * transform.forward;
        Gizmos.DrawLine(pos, pos + left * radius);
        Gizmos.DrawLine(pos, pos + right * radius);

        Gizmos.color = Color.cyan;
        Gizmos.DrawWireSphere(pos, _closeSenseRadius);

        // Vùng nghe + 3 vòng leash quanh điểm nhà
        if (_aiConfig != null)
        {
            Gizmos.color = new Color(0.6f, 0.6f, 1f);
            Gizmos.DrawWireSphere(pos, _aiConfig.HearingRadius);

            Vector3 home = Application.isPlaying ? _homePosition : pos;
            Gizmos.color = Color.green; Gizmos.DrawWireSphere(home, _aiConfig.PatrolRadius);
            Gizmos.color = new Color(1f, 0.5f, 0f); Gizmos.DrawWireSphere(home, _aiConfig.SoftLeashRadius);
            Gizmos.color = Color.magenta; Gizmos.DrawWireSphere(home, _aiConfig.HardLeashRadius);
        }

        if (Application.isPlaying)
        {
            if (_enemyWeapon != null)
            {
                Gizmos.color = Color.red;
                Gizmos.DrawWireSphere(pos, _enemyWeapon.GetAttackRange());
            }
            if (_walkPointSet)
            {
                Gizmos.color = Color.green;
                Gizmos.DrawLine(pos, _walkPoint);
                Gizmos.DrawSphere(_walkPoint, 0.25f);
            }
        }
    }
}