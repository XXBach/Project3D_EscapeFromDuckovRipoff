using UnityEngine;
using UnityEngine.Animations;
using UnityEngine.Events;
using DG.Tweening;
using System.Collections;

#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

/* Note: animations are called via the controller for both the character and capsule using animator null checks
 */

namespace StarterAssets
{
    [RequireComponent(typeof(CharacterController))]
#if ENABLE_INPUT_SYSTEM
    [RequireComponent(typeof(PlayerInput))]
#endif
    public class ThirdPersonController : MonoBehaviour
    {
        [Header("Player")]
        [Tooltip("Speed source class")]
        public ISpeedSource SpeedSource;
        [SerializeField] private Animator _animator;

        [Tooltip("How fast the character turns to face movement direction")]
        [Range(0.0f, 0.3f)]
        public float RotationSmoothTime = 0.12f;

        [Tooltip("Acceleration and deceleration")]
        public float SpeedChangeRate = 10.0f;

        public AudioClip LandingAudioClip;
        public AudioClip[] FootstepAudioClips;
        [Range(0, 1)] public float FootstepAudioVolume = 0.5f;

        [Space(10)]
        [Tooltip("The height the player can jump")]
        public float JumpHeight = 1.2f;

        [Tooltip("The character uses its own gravity value. The engine default is -9.81f")]
        public float Gravity = -15.0f;

        [Space(10)]
        [Tooltip("Time required to pass before being able to jump again. Set to 0f to instantly jump again")]
        public float JumpTimeout = 0.50f;

        [Tooltip("Time required to pass before entering the fall state. Useful for walking down stairs")]
        public float FallTimeout = 0.15f;

        [Header("Player Grounded")]
        [Tooltip("If the character is grounded or not. Not part of the CharacterController built in grounded check")]
        public bool Grounded = true;

        [Tooltip("Useful for rough ground")]
        public float GroundedOffset = -0.14f;

        [Tooltip("The radius of the grounded check. Should match the radius of the CharacterController")]
        public float GroundedRadius = 0.28f;

        [Tooltip("What layers the character uses as ground")]
        public LayerMask GroundLayers;

        [Header("Cinemachine")]
        [Tooltip("The follow target set in the Cinemachine Virtual Camera that the camera will follow")]
        public GameObject CinemachineCameraTarget;

        [Tooltip("How far in degrees can you move the camera up")]
        public float TopClamp = 70.0f;

        [Tooltip("How far in degrees can you move the camera down")]
        public float BottomClamp = -30.0f;

        [Tooltip("Additional degress to override the camera. Useful for fine tuning camera position when locked")]
        public float CameraAngleOverride = 0.0f;

        [Tooltip("For locking the camera position on all axis")]
        public bool LockCameraPosition = false;

        [Header("Aim")]
        [SerializeField] private LayerMask _groundMask = ~0;
        [Tooltip("Dead zone for aiming")]
        [SerializeField] private float _aimDeadZone = 0.2f;
        [Tooltip("Camera for aiming")]
        [SerializeField] private Camera _mainCamera;
        [Tooltip("Rotation speed for aiming")]
        [SerializeField] private float _rotationSpeed = 0f;
        [Tooltip("Crosshair prefabs")]
        [SerializeField] private RectTransform _crosshair;
        [SerializeField] private Canvas _canvas;

        [Header("Dodge")]
        [SerializeField] private PlayerDodgeConfiguration _dodgeConfig;

        [Header("Animation Sync")]
        [Tooltip("Tốc độ (m/s) mà clip Walk được làm ra. Chỉnh bằng mắt cho hết trượt")]
        [SerializeField] private float _walkClipSpeed = 2f;
        [Tooltip("Tốc độ (m/s) mà clip Sprint được làm ra")]
        [SerializeField] private float _sprintClipSpeed = 5.335f;
        [SerializeField] private float _minAnimPlayback = 0.3f;
        [SerializeField] private float _maxAnimPlayback = 2f;
        [SerializeField] private LayeredAimRotation _aimRotation;

        private float _dodgeStartTime;
        private Vector3 _dodgeDirection;
        private float _nextDodgeAvailableTime;
        public bool IsInvincible;
        [Header("Inventory")]
        private bool _inventoryOpen;
        [Header("World Movement")]
        [Tooltip("Góc (độ) của hướng 'W' quanh trục Y thế giới. 0 = W đi theo +Z")]
        [SerializeField] private float _worldMoveYaw = 0f;
        public enum MoveReference { Camera, Character }

        [SerializeField] private MoveReference _moveReference = MoveReference.Character;
        // cinemachine
        private float _cinemachineTargetYaw;
        private float _cinemachineTargetPitch;

        // player
        private float _speed;
        private Vector2 _moveBlend;   // x: trái/phải, y: lùi/tiến
        private float _targetRotation = 0.0f;
        private float _rotationVelocity;
        private float _verticalVelocity;
        private float _terminalVelocity = 53.0f;
        private Vector3 _originalCrosshairRotation;
        private Vector3 _originalCrosshairScale;
        [Tooltip("Move speed of the character in m/s")]
        public float MoveSpeed = 2.0f;

        [Tooltip("Sprint speed of the character in m/s")]
        public float SprintSpeed = 5.335f;
        public PlayerState MCState = PlayerState.Normal;

        // timeout deltatime
        private float _jumpTimeoutDelta;
        private float _fallTimeoutDelta;

        // animation IDs
        private int _animIDIdle;
        private int _animIDMotionSpeed;
        private int _animIDDodge;
        private int _animIDInteract;
        private int _animIDSpeedX;
        private int _animIDSpeedY;

#if ENABLE_INPUT_SYSTEM
        private PlayerInput _playerInput;
#endif

        private CharacterController _controller;
        private StarterAssetsInputs _input;
        private Coroutine _dodgeRoutine;

        private const float _threshold = 0.01f;

        private bool _hasAnimator;

        private bool IsCurrentDeviceMouse
        {
            get
            {
#if ENABLE_INPUT_SYSTEM
                return _playerInput.currentControlScheme == "KeyboardMouse";
#else
				return false;
#endif
            }
        }


        private void Awake()
        {
            _originalCrosshairScale = _crosshair.localScale;
            _originalCrosshairRotation = _crosshair.localRotation.eulerAngles;
            IsInvincible = false;
        }

        private void Start()
        {
            _cinemachineTargetYaw = CinemachineCameraTarget.transform.rotation.eulerAngles.y;
            
            _hasAnimator = _animator != null;
            _controller = GetComponent<CharacterController>();
            _input = GetComponent<StarterAssetsInputs>();
            SpeedSource = GetComponent<ISpeedSource>();
#if ENABLE_INPUT_SYSTEM
            _playerInput = GetComponent<PlayerInput>();
#else
			Debug.LogError( "Starter Assets package is missing dependencies. Please use Tools/Starter Assets/Reinstall Dependencies to fix it");
#endif

            AssignAnimationIDs();

            // reset our timeouts on start
            _jumpTimeoutDelta = JumpTimeout;
            _fallTimeoutDelta = FallTimeout;
            MCState = PlayerState.Normal;
        }

        private void Update()
        {

            JumpAndGravity();
            GroundedCheck();
            HandleDodge();

            if (MCState == PlayerState.Dodge)
            {
                // Dodge tự điều khiển chuyển động; vẫn cập nhật crosshair theo chuột
                if (Mouse.current != null) UpdateCursorCrosshair(Mouse.current.position.ReadValue());
            }
            else
            {
                Move();
            }
            AimAndAttack();
        }

        private void LateUpdate()
        {
            CameraRotation();
        }

        private void AssignAnimationIDs()
        {
            //_animIDWalk = Animator.StringToHash("isWalking");
            //_animIDSprint = Animator.StringToHash("isSprinting");
            //_animIDDodge = Animator.StringToHash("isDodging");
            _animIDInteract = Animator.StringToHash("isInteracting");
            _animIDMotionSpeed = Animator.StringToHash("motionSpeed");
            _animIDSpeedX = Animator.StringToHash("SpeedX");
            _animIDSpeedY = Animator.StringToHash("SpeedZ");
        }

        private void GroundedCheck()
        {
            // set sphere position, with offset
            Vector3 spherePosition = new Vector3(transform.position.x, transform.position.y - GroundedOffset,
                transform.position.z);
            Grounded = Physics.CheckSphere(spherePosition, GroundedRadius, GroundLayers,
                QueryTriggerInteraction.Ignore);

            // update animator if using character
            if (_hasAnimator)
            {
                _animator.SetBool(_animIDIdle, Grounded);
            }
        }

        private void CameraRotation()
        {
            //_cinemachineTargetPitch = 50f;
            //_cinemachineTargetYaw = 0f;
            // if there is an input and camera position is not fixed
            if (_input.look.sqrMagnitude >= _threshold && !LockCameraPosition)
            {
                //Don't multiply mouse input by Time.deltaTime;
                float deltaTimeMultiplier = IsCurrentDeviceMouse ? 1.0f : Time.deltaTime;

                _cinemachineTargetYaw += _input.look.x * deltaTimeMultiplier;
                _cinemachineTargetPitch += _input.look.y * deltaTimeMultiplier;
            }

            // clamp our rotations so our values are limited 360 degrees
            _cinemachineTargetYaw = ClampAngle(_cinemachineTargetYaw, float.MinValue, float.MaxValue);
            _cinemachineTargetPitch = ClampAngle(_cinemachineTargetPitch, BottomClamp, TopClamp);

            // Cinemachine will follow this target
            CinemachineCameraTarget.transform.rotation = Quaternion.Euler(_cinemachineTargetPitch + CameraAngleOverride,
                _cinemachineTargetYaw, 0.0f);

            //// Góc cố định kiểu Duckov
            //_cinemachineTargetPitch = 50f;
            //_cinemachineTargetYaw = 0f;

            //CinemachineCameraTarget.transform.rotation =
            //    Quaternion.Euler(_cinemachineTargetPitch, _cinemachineTargetYaw, 0f);
        }

        private void Move()
        {
            float effectiveSpeed = SpeedSource.EffectiveSpeed;
            MoveSpeed = effectiveSpeed;
            SprintSpeed = effectiveSpeed * 2.0f;
            float targetSpeed = _input.sprint ? SprintSpeed : MoveSpeed;
            if (_input.move == Vector2.zero) targetSpeed = 0.0f;

            float currentHorizontalSpeed = new Vector3(_controller.velocity.x, 0.0f, _controller.velocity.z).magnitude;

            float speedOffset = 0.1f;
            float inputMagnitude = _input.analogMovement ? _input.move.magnitude : 1f;

            if (currentHorizontalSpeed < targetSpeed - speedOffset ||
                currentHorizontalSpeed > targetSpeed + speedOffset)
            {
                _speed = Mathf.Lerp(currentHorizontalSpeed, targetSpeed * inputMagnitude,
                    Time.deltaTime * SpeedChangeRate);
                _speed = Mathf.Round(_speed * 1000f) / 1000f;
            }
            else
            {
                _speed = targetSpeed;
            }

            // Xoay theo con trỏ chuột
            //if (MCState != PlayerState.Looting && TryGetAimDirection(out Vector3 aimDir))
            //{
            //    _targetRotation = Mathf.Atan2(aimDir.x, aimDir.z) * Mathf.Rad2Deg;

            //    float rotation = _rotationSpeed <= 0f
            //        ? _targetRotation
            //        : Mathf.MoveTowardsAngle(transform.eulerAngles.y, _targetRotation, _rotationSpeed * Time.deltaTime);

            //    transform.rotation = Quaternion.Euler(0f, rotation, 0f);
            //}
            if (MCState != PlayerState.Looting && TryGetAimDirection(out Vector3 aimDir))
                _aimRotation.SetAim(aimDir);

            // Di chuyển theo hướng camera, độc lập với hướng nhìn
            Vector3 inputDirection = GetMoveDirection();

            _controller.Move(inputDirection * (_speed * Time.deltaTime) + new Vector3(0.0f, _verticalVelocity, 0.0f) * Time.deltaTime);

            Vector3 localDirection = transform.InverseTransformDirection(inputDirection);
            Vector2 targetBlend = new Vector2(localDirection.x, localDirection.z) * (_input.sprint ? 2f : 1f);
            _moveBlend = Vector2.Lerp(_moveBlend, targetBlend, Time.deltaTime * SpeedChangeRate);
            if (_moveBlend.sqrMagnitude < 0.0001f) _moveBlend = Vector2.zero;

            // Chống trượt chân: tốc độ phát = tốc độ thật / tốc độ gốc của clip
            float blendAmount = _moveBlend.magnitude;
            float clipSpeed = Mathf.Lerp(_walkClipSpeed, _sprintClipSpeed, blendAmount - 1f);
            float playback = blendAmount > 0.01f
                ? Mathf.Clamp(_speed / clipSpeed, _minAnimPlayback, _maxAnimPlayback)
                : 1f;
            if (_hasAnimator)
            {
                _animator.SetFloat(_animIDSpeedX, _moveBlend.x);
                _animator.SetFloat(_animIDSpeedY, _moveBlend.y);
                _animator.SetFloat(_animIDMotionSpeed, playback);
            }
            if (_input.move != Vector2.zero && Time.frameCount % 30 == 0)
                Debug.Log($"animator={(_animator ? _animator.name : "NULL")}, id={(_animator ? _animator.GetEntityId() : 0)}, has={_hasAnimator}, blend={_moveBlend}", _animator);
        }

        private void JumpAndGravity()
        {
            if (Grounded)
            {
                // reset the fall timeout timer
                _fallTimeoutDelta = FallTimeout;

                // update animator if using character
                //if (_hasAnimator)
                //{
                //    _animator.SetBool(_animIDJump, false);
                //    _animator.SetBool(_animIDFreeFall, false);
                //}

                // stop our velocity dropping infinitely when grounded
                if (_verticalVelocity < 0.0f)
                {
                    _verticalVelocity = -2f;
                }

                // Jump
                if (_input.jump && _jumpTimeoutDelta <= 0.0f)
                {
                    // the square root of H * -2 * G = how much velocity needed to reach desired height
                    _verticalVelocity = Mathf.Sqrt(JumpHeight * -2f * Gravity);

                    // update animator if using character
                    //if (_hasAnimator)
                    //{
                    //    _animator.SetBool(_animIDJump, true);
                    //}
                }

                // jump timeout
                if (_jumpTimeoutDelta >= 0.0f)
                {
                    _jumpTimeoutDelta -= Time.deltaTime;
                }
            }
            else
            {
                // reset the jump timeout timer
                _jumpTimeoutDelta = JumpTimeout;

                // fall timeout
                if (_fallTimeoutDelta >= 0.0f)
                {
                    _fallTimeoutDelta -= Time.deltaTime;
                }
                else
                {
                    // update animator if using character
                    //if (_hasAnimator)
                    //{
                    //    _animator.SetBool(_animIDFreeFall, true);
                    //}
                }

                // if we are not grounded, do not jump
                _input.jump = false;
            }

            // apply gravity over time if under terminal (multiply by delta time twice to linearly speed up over time)
            if (_verticalVelocity < _terminalVelocity)
            {
                _verticalVelocity += Gravity * Time.deltaTime;
            }
        }
        private void AimAndAttack()
        {
            var actions = _playerInput.actions;
            bool _aimAllow = MCState != PlayerState.Looting && MCState != PlayerState.Dead;
            if (_aimAllow && actions["Aim"].IsPressed())
                Bus<Aim>.Raise(new Aim(true));
           
            if(actions["Aim"].WasReleasedThisFrame())
                Bus<Aim>.Raise(new Aim(false));

            if (actions["Attack"].IsPressed() && MCState == PlayerState.Normal && _aimAllow)
                Bus<AttackTriggered>.Raise(new AttackTriggered(actions["Attack"].WasPressedThisFrame()));

            if (actions["Reload"].WasPressedThisFrame() && MCState == PlayerState.Normal && _aimAllow)
                Bus<Reload>.Raise(new Reload());
        }
        private void HandleDodge()
        {
            if (MCState != PlayerState.Normal) return;
            if (!_playerInput.actions["Dodge"].WasPressedThisFrame()) return;
            if (Time.time < _nextDodgeAvailableTime) return;

            // Có input di chuyển thì lăn theo hướng đó, không thì lăn theo hướng đang nhìn
            Vector3 dir = GetMoveDirection();
            if (dir == Vector3.zero) dir = transform.forward;
            dir.y = 0f;
            _dodgeDirection = dir.normalized;
            if (_hasAnimator)
            {
                //_animator.SetBool(_animIDWalk, false);
                //_animator.SetBool(_animIDSprint, false);
                _animator.SetBool(_animIDInteract, false);
                //_animator.SetBool(_animIDDodge, true);
            }
            _dodgeRoutine = StartCoroutine(DodgingCoroutine());

        }
        private IEnumerator DodgingCoroutine()
        {
            MCState = PlayerState.Dodge;
            _dodgeStartTime = Time.time;



            float duration = Mathf.Max(0.01f, _dodgeConfig.DodgeTime);
            _nextDodgeAvailableTime = _dodgeStartTime + duration + _dodgeConfig.DodgeCooldown;

            float iFrameDuration = duration * Mathf.Clamp01(_dodgeConfig.IFrameCoefficient);
            bool invincible = iFrameDuration > 0f;
            if (invincible) SetInvincible(true);

            transform.rotation = Quaternion.LookRotation(_dodgeDirection);

            float elapsed = 0f;
            float prevDistance = 0f;
            while (elapsed < duration)
            {
                elapsed += Time.deltaTime;
                float t = Mathf.Clamp01(elapsed / duration);

                if (invincible && elapsed >= iFrameDuration)
                {
                    SetInvincible(false);
                    invincible = false;
                }

                // Ease-out: lao nhanh lúc đầu rồi chậm dần; tổng quãng đường luôn = DodgeDistance
                float distance = _dodgeConfig.DodgeDistance * (1f - (1f - t) * (1f - t));
                float step = distance - prevDistance;
                prevDistance = distance;

                _controller.Move(_dodgeDirection * step + Vector3.up * (_verticalVelocity * Time.deltaTime));
                yield return null;
                
            }

            if (invincible) SetInvincible(false);
            if (MCState == PlayerState.Dodge) MCState = _inventoryOpen ? PlayerState.Looting : PlayerState.Normal;
            _dodgeRoutine = null;
            //if(_hasAnimator) _animator.SetBool(_animIDDodge, false);
        }
        private static float ClampAngle(float lfAngle, float lfMin, float lfMax)
        {
            if (lfAngle < -360f) lfAngle += 360f;
            if (lfAngle > 360f) lfAngle -= 360f;
            return Mathf.Clamp(lfAngle, lfMin, lfMax);
        }

        private void OnDrawGizmosSelected()
        {
            Color transparentGreen = new Color(0.0f, 1.0f, 0.0f, 0.35f);
            Color transparentRed = new Color(1.0f, 0.0f, 0.0f, 0.35f);

            if (Grounded) Gizmos.color = transparentGreen;
            else Gizmos.color = transparentRed;

            // when selected, draw a gizmo in the position of, and matching radius of, the grounded collider
            Gizmos.DrawSphere(
                new Vector3(transform.position.x, transform.position.y - GroundedOffset, transform.position.z),
                GroundedRadius);
        }

        private void OnFootstep(AnimationEvent animationEvent)
        {
            if (animationEvent.animatorClipInfo.weight > 0.5f)
            {
                if (FootstepAudioClips.Length > 0)
                {
                    var index = Random.Range(0, FootstepAudioClips.Length);
                    AudioSource.PlayClipAtPoint(FootstepAudioClips[index], transform.TransformPoint(_controller.center), FootstepAudioVolume);
                }
            }
        }

        private void OnLand(AnimationEvent animationEvent)
        {
            if (animationEvent.animatorClipInfo.weight > 0.5f)
            {
                AudioSource.PlayClipAtPoint(LandingAudioClip, transform.TransformPoint(_controller.center), FootstepAudioVolume);
            }
        }
        private bool TryGetMouseWorldPointPhysics(out Vector3 point)
        {
            point = default;
            if (Mouse.current == null || _mainCamera == null) return false;
            Vector2 mousePos = Mouse.current.position.ReadValue();
            UpdateCursorCrosshair(mousePos);
            Ray ray = _mainCamera.ScreenPointToRay(mousePos);

            if (Physics.Raycast(ray, out RaycastHit hit, 200f, _groundMask, QueryTriggerInteraction.Ignore))
            {
                point = hit.point;
                return true;
            }

            return false;
        }

        // Hướng nhìn (đã bỏ trục Y) từ player tới con trỏ chuột
        private bool TryGetAimDirection(out Vector3 direction)
        {
            direction = default;
            if (!TryGetMouseWorldPointPhysics(out Vector3 point)) return false;

            direction = point - transform.position;
            direction.y = 0f;

            if (direction.sqrMagnitude < _aimDeadZone * _aimDeadZone) return false;

            direction.Normalize();
            return true;
        }
        private Vector3 GetMoveDirection()
        {
            if (_moveReference == MoveReference.Camera)
                return GetCameraRelativeMoveDirection();

            if (_input.move == Vector2.zero) return Vector3.zero;

            // W/S = tiến/lùi, A/D = trái/phải theo hướng nhân vật
            Vector3 localInput = new Vector3(_input.move.x, 0f, _input.move.y);
            return transform.TransformDirection(localInput).normalized;
        }
        private Vector3 GetCameraRelativeMoveDirection()
        {
            if (_input.move == Vector2.zero || _mainCamera == null) return Vector3.zero;

            Transform cam = _mainCamera.transform;

            // Chiếu hướng camera xuống mặt phẳng ngang
            Vector3 camForward = Vector3.ProjectOnPlane(cam.forward, Vector3.up);
            Vector3 camRight = Vector3.ProjectOnPlane(cam.right, Vector3.up);

            // Phòng trường hợp camera nhìn thẳng xuống đất (forward gần như song song trục Y)
            if (camForward.sqrMagnitude < 0.0001f)
                camForward = Vector3.ProjectOnPlane(cam.up, Vector3.up);

            camForward.Normalize();
            camRight.Normalize();

            return (camForward * _input.move.y + camRight * _input.move.x).normalized;
        }
        private void UpdateCursorCrosshair(Vector2 mousePos)
        {
            if (_canvas.renderMode == RenderMode.ScreenSpaceOverlay)
            {
                _crosshair.position = mousePos;
            }
            else
            {
                // Screen Space - Camera / World Space
                RectTransformUtility.ScreenPointToLocalPointInRectangle(
                    (RectTransform)_canvas.transform,
                    mousePos,
                    _canvas.worldCamera,
                    out Vector2 localPoint);

                _crosshair.localPosition = localPoint;
            }
        }
        private void HandleSpeedChange(SpeedChange args)
        {
            if (args._character.gameObject == this.gameObject)
            {
                MoveSpeed = args._character.GetCurrentSpeed();
                SprintSpeed = MoveSpeed * 2.0f;
            }
        }
        private void SetInvincible(bool value)
        {
            IsInvincible = value;
            Bus<Dodge>.Raise(new Dodge(value));
        }
        private void OnDisable()
        {
            if (_dodgeRoutine != null) StopCoroutine(_dodgeRoutine);
            _dodgeRoutine = null;
            if (IsInvincible) SetInvincible(false);
            if (MCState == PlayerState.Dodge) MCState = PlayerState.Normal;
            Bus<InventoryStateChanged>.OnEvent -= HandleInventoryState;
            Bus<GameOver>.OnEvent -= HandleGameOver;
            Bus<Interacting>.OnEvent -= HandleInteracting;
        }
        private void OnEnable()
        {
            Bus<InventoryStateChanged>.OnEvent += HandleInventoryState;
            Bus<GameOver>.OnEvent += HandleGameOver;
            Bus<Interacting>.OnEvent += HandleInteracting;
        }
        private void HandleInventoryState(InventoryStateChanged e)
        {
            _inventoryOpen = e._isOpen;
            if (MCState == PlayerState.Dead) return;
            if (e._isOpen)
            {
                Bus<Aim>.Raise(new Aim(false));
                if (MCState == PlayerState.Normal) MCState = PlayerState.Looting;
            }
            else if (MCState == PlayerState.Looting) MCState = PlayerState.Normal;
        }
        private void HandleInteracting(Interacting e)
        {
            if(!_hasAnimator) return;
            _animator.SetBool(_animIDInteract, e._isInteracting);
            StartCoroutine(InteratingWaitForMSecs(1.1f));
        }
        private IEnumerator InteratingWaitForMSecs(float seconds)
        {
            yield return new WaitForSeconds(seconds);
            _animator.SetBool(_animIDInteract, false);
        }
        private void HandleGameOver(GameOver _) { MCState = PlayerState.Dead; }
    }
}