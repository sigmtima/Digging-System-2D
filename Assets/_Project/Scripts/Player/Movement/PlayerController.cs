using _Project.Scripts.Core;
using _Project.Scripts.Input;
using Core;
using UnityEngine;

namespace _Project.Scripts.Player.Movement
{
    public class PlayerController : StateMachine<PlayerContext>, IPlayerPositionProvider
    {
        [SerializeField] private InputManager inputManager;

        [SerializeField] private MovementData movementData;

        [Header("Visuals & Animation Sync")] [SerializeField]
        private Animator bodyAnimator;

        public Transform visualParent;
        [SerializeField] private float animationSpeed = 1;

        [Header("Jump Settings")] [SerializeField]
        private Transform groundCheck;

        [SerializeField] private float checkRadius = 0.12f;
        public bool isGrounded;

        private PlayerContext _context;

        private Rigidbody2D _playerRigidbody;

        public InputManager InputManager => inputManager;
        public PlayerIdleState IdleState { get; private set; }

        public PlayerDiggingState DiggingState { get; private set; }

        public PlayerJumpState JumpState { get; private set; }

        public PlayerMoveState MoveState { get; private set; }

        public MovementData MovementData => movementData;

        public bool CanDig => isGrounded && CurrentState != DiggingState;

        private void Awake()
        {
            _playerRigidbody = GetComponent<Rigidbody2D>();
            _context = new PlayerContext(this, _playerRigidbody, bodyAnimator, inputManager);
            IdleState = new PlayerIdleState(_context);
            MoveState = new PlayerMoveState(_context);
            JumpState = new PlayerJumpState(_context);
            DiggingState = new PlayerDiggingState(_context);

            DontDestroyOnLoad(gameObject);

            if (_playerRigidbody == null) Debug.LogError("Rigidbody не найден на объекте!");

            if (visualParent == null) visualParent = transform;
        }

        private void Start()
        {
            ChangeState(IdleState);
            bodyAnimator.speed = animationSpeed;
        }

        protected override void FixedUpdate()
        {
            isGrounded =
                Physics2D.OverlapCircle(groundCheck.position, checkRadius, MovementData.JumpData.GroundLayer) != null;
            base.FixedUpdate();
        }

        public void OnDisable()
        {
        }

        public Vector2 Position => transform.position;

        public void JumpPressed()
        {
            if (!isGrounded) return;
            isGrounded = false;
            ChangeState(JumpState);
        }
    }
}