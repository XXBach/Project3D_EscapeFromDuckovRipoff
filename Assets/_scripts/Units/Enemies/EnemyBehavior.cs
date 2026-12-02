using UnityEngine;
using UnityEngine.AI;

/// <summary>
/// AI của Enemy: Patrol -> Chase (khi phát hiện Player) -> Attack (bằng IEnemyWeapon đang cầm).
///
/// Luồng mỗi frame (Update):
///   1. UpdateSensors : tính _playerInSightRange / _playerInAttackRange
///   2. UpdateState   : chọn Patrol / Chase / Attack dựa trên 2 biến trên
///   3. chạy hàm của state hiện tại: Patrolling() / Chasing() / Attacking()
///
/// Yêu cầu: NavMeshAgent phải nằm TRÊN CÙNG GameObject với script này (object gốc của enemy).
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

    [Header("Layers")]
    [Tooltip("Layer mặt đất, dùng khi chọn điểm đi tuần")]
    [SerializeField] private LayerMask _ground;
    [Tooltip("Layer vật cản (tường...), chặn tầm nhìn")]
    [SerializeField] private LayerMask _obstacle;

    [Header("Patrolling Settings")]
    [SerializeField] private float _walkPointRange = 8f;
    [Tooltip("Đứng nghỉ bao lâu (giây) khi tới điểm tuần tra")]
    [SerializeField] private float _patrolWaitTime = 1f;

    [Header("Detection Settings")]
    [Tooltip("Để trống: tự tìm CharacterDataManager có Domain = Player")]
    [SerializeField] private CharacterDataManager _player;
    [Tooltip("Player lại gần hơn khoảng này thì bị phát hiện kể cả đứng sau lưng (vẫn cần không bị tường chắn)")]
    [SerializeField] private float _closeSenseRadius = 2.5f;
    [Tooltip("Khi đã phát hiện, tầm nhìn được nhân thêm hệ số này (không còn bị giới hạn góc nhìn)")]
    [SerializeField] private float _chaseRadiusMultiplier = 1.5f;
    [Tooltip("Mất dấu Player bao lâu (giây) thì bỏ cuộc và quay lại Patrol")]
    [SerializeField] private float _loseSightDelay = 3f;
    [Tooltip("Độ cao điểm ngắm so với chân Player (ngực)")]
    [SerializeField] private float _aimHeight = 1f;

    [Header("Chasing Settings")]
    [SerializeField] private float _chaseSpeedMultiplier = 2f;

    [Header("Attacking Settings")]
    [Tooltip("Từ lúc vào trạng thái Attack tới phát đánh/bắn đầu tiên (cho Player thời gian phản ứng)")]
    [SerializeField] private float _attackReactionDelay = 0.4f;
    [Tooltip("Tốc độ xoay mặt về phía Player (độ/giây)")]
    [SerializeField] private float _turnSpeed = 540f;
    [Tooltip("Chỉ đánh/bắn khi đã quay mặt lệch Player không quá góc này (độ)")]
    [SerializeField] private float _attackAngleTolerance = 15f;

    [Header("Debug (chỉ để xem khi đang Play)")]
    [SerializeField] private EnemyState _currentEnemyState = EnemyState.Idle;

    private EnemyState _previousEnemyState = EnemyState.Idle;
    private IEnemyWeapon _enemyWeapon;
    private bool _isActive = true;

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

        // Cùng kiểu với CrosshairController: Inspector không hiện được interface nên kéo MonoBehaviour rồi ép kiểu.
        if (_enemyWeaponBehaviour != null) _enemyWeapon = _enemyWeaponBehaviour as IEnemyWeapon;
        if (_enemyWeapon == null) _enemyWeapon = GetComponentInChildren<IEnemyWeapon>(true);

        if (_enemyDataManager == null || _enemyNavMeshAgent == null || _enemyWeapon == null)
        {
            Debug.LogError("EnemyBehavior: thiếu CharacterDataManager, NavMeshAgent hoặc vũ khí (IEnemyWeapon). Script bị tắt.", this);
            enabled = false;
            return;
        }

        if (_enemyNavMeshAgent.transform != transform)
        {
            Debug.LogWarning("EnemyBehavior: NavMeshAgent đang nằm ở object con, trong khi script này di chuyển object gốc. " +
                             "Hãy chuyển NavMeshAgent lên cùng object với EnemyBehavior.", this);
        }

        _currentEnemyState = EnemyState.Idle;
        _previousEnemyState = EnemyState.Idle;
        _isActive = true;
    }

    private void Start()
    {
        TryFindPlayer();
    }

    private void OnEnable()
    {
        Bus<GameOver>.OnEvent += HandleGameOver;
        Bus<CharacterDied>.OnEvent += HandleCharacterDied;
    }

    private void OnDisable()
    {
        Bus<GameOver>.OnEvent -= HandleGameOver;
        Bus<CharacterDied>.OnEvent -= HandleCharacterDied;
    }

    private void Update()
    {
        if (!_isActive) return;

        if (_player == null) TryFindPlayer();
        if (!_enemyNavMeshAgent.isOnNavMesh) return;   // chưa đứng trên NavMesh thì chưa thể di chuyển

        UpdateSensors();
        UpdateState();
        UpdateAgentSpeed();

        switch (_currentEnemyState)
        {
            case EnemyState.Patrol: Patrolling(); break;
            case EnemyState.Chase: Chasing(); break;
            case EnemyState.Attack: Attacking(); break;
        }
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

        // Chưa phát hiện thì phải nằm trong nón nhìn (giống FieldOfView của Player).
        // Đã phát hiện, hoặc Player ở rất gần thì không cần xét góc.
        if (!alerted && distance > _closeSenseRadius)
        {
            float halfAngle = _enemyDataManager.GetCurrentEyeSightViewAngle() * 0.5f;
            if (Vector3.Angle(transform.forward, toPlayer) > halfAngle) return;
        }

        if (!HasLineOfSight()) return;   // bị tường chắn

        _playerInSightRange = true;

        float attackRange = _enemyWeapon.GetAttackRange();
        if (_currentEnemyState == EnemyState.Attack) attackRange *= 1.15f;   // tránh nhấp nháy Attack <-> Chase ở rìa tầm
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
        // Nhớ vị trí cuối cùng thấy Player để còn đuổi theo một lúc khi bị mất dấu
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
                _enemyNavMeshAgent.updateRotation = false;   // tự xoay mặt về phía Player trong Attacking()
                break;
        }
    }

    private void UpdateAgentSpeed()
    {
        float baseSpeed = _enemyDataManager.GetCurrentSpeed();
        _enemyNavMeshAgent.speed = _currentEnemyState == EnemyState.Chase ? baseSpeed * _chaseSpeedMultiplier : baseSpeed;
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

        // Tới nơi (so khoảng cách trên mặt phẳng ngang) -> nghỉ một lúc rồi chọn điểm mới
        Vector3 distanceToWalkPoint = transform.position - _walkPoint;
        distanceToWalkPoint.y = 0f;
        bool reached = distanceToWalkPoint.magnitude < 1f;

        // Đường đi không tới được -> bỏ điểm này
        bool unreachable = !_enemyNavMeshAgent.pathPending && _enemyNavMeshAgent.pathStatus != NavMeshPathStatus.PathComplete;

        if (reached || unreachable)
        {
            _walkPointSet = false;
            _patrolWaitTimer = _patrolWaitTime;
        }
    }

    private void SearchWalkPoint()
    {
        float randomZ = Random.Range(-_walkPointRange, _walkPointRange);
        float randomX = Random.Range(-_walkPointRange, _walkPointRange);
        Vector3 candidate = new Vector3(transform.position.x + randomX, transform.position.y, transform.position.z + randomZ);

        // 1. Phía dưới điểm đó phải có mặt đất (như code cũ)
        if (!Physics.Raycast(candidate, Vector3.down, 2f, _ground)) return;

        // 2. Điểm đó phải nằm trên NavMesh để agent đi tới được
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
            // Đang thấy Player: dừng lại ở khoảng 80% tầm đánh
            _enemyNavMeshAgent.stoppingDistance = _enemyWeapon.GetAttackRange() * 0.8f;
            _enemyNavMeshAgent.SetDestination(_player.transform.position);
        }
        else
        {
            // Mất dấu: chạy tới vị trí cuối cùng thấy Player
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

        if (Time.time < _nextAttackTime) return;   // chưa hết thời gian phản ứng
        if (!_enemyWeapon.CanAttack) return;       // vũ khí đang cooldown / reload / vung

        Vector3 toPlayer = playerPos - transform.position;
        toPlayer.y = 0f;
        if (Vector3.Angle(transform.forward, toPlayer) > _attackAngleTolerance) return;   // chưa quay mặt kịp

        Vector3 aimPoint = playerPos + Vector3.up * _aimHeight;
        _enemyWeapon.Attack(_player, aimPoint);
    }

    // Chỉ xoay quanh trục Y (code cũ dùng LookAt nên enemy bị cúi/ngửa theo độ cao Player)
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
        _nextFindPlayerTime = Time.time + 1f;   // tìm tối đa 1 lần/giây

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
        // Player chết: enemy dừng mọi hành động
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

        // Vàng: tầm nhìn + nón nhìn
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(pos, radius);
        Vector3 left = Quaternion.Euler(0f, -angle * 0.5f, 0f) * transform.forward;
        Vector3 right = Quaternion.Euler(0f, angle * 0.5f, 0f) * transform.forward;
        Gizmos.DrawLine(pos, pos + left * radius);
        Gizmos.DrawLine(pos, pos + right * radius);

        // Xanh lơ: vùng cảm nhận gần
        Gizmos.color = Color.cyan;
        Gizmos.DrawWireSphere(pos, _closeSenseRadius);

        if (Application.isPlaying)
        {
            // Đỏ: tầm đánh của vũ khí
            if (_enemyWeapon != null)
            {
                Gizmos.color = Color.red;
                Gizmos.DrawWireSphere(pos, _enemyWeapon.GetAttackRange());
            }
            // Xanh lá: điểm đi tuần hiện tại
            if (_walkPointSet)
            {
                Gizmos.color = Color.green;
                Gizmos.DrawLine(pos, _walkPoint);
                Gizmos.DrawSphere(_walkPoint, 0.25f);
            }
        }
    }
}