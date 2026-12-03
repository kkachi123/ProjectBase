namespace ProjectRE
{
    using UnityEngine;
    [RequireComponent(typeof(AgentImpactHandler))]
    [RequireComponent(typeof(PlayerAnimator))]
    [RequireComponent(typeof(PlayerInput), typeof(AgentMeleeHitHandler2D))]
    [RequireComponent(typeof(AgentDashHandler2D), typeof(WallDetector))]
    [RequireComponent(typeof(GroundDetector), typeof(GroundedMotor2D))]
    /// <summary>
    /// Player 전용 컴포넌트·공격 Handler·FSM 초기화.
    /// </summary>
    [RequireComponent(typeof(PlayerAttackHandler))]
    public class PlayerController : AgentController
    {

        [SerializeField] private PlayerMotorData _motorData;
        private PlayerAttackHandler _attackHandler;

        public Stamina Stamina { get; private set; }
        public bool IsReady { get; private set; }

        private PlayerInput _playerInput;
        private AgentDashHandler2D _dashHandler;
        private WallDetector _wallDetector;
        private GroundDetector _groundDetector;

        protected override void Awake()
        {
            base.Awake();
            _groundDetector = GetComponent<GroundDetector>();
            var motor = GetComponent<GroundedMotor2D>();
            var movement = new GroundedMovementHandler2D(motor, _motorData);
            _attackHandler = GetComponent<PlayerAttackHandler>();

            var playerAnimator = GetComponent<PlayerAnimator>();
            playerAnimator.Initialize();
            Stamina = GetComponent<Stamina>();
            Stamina?.Initialize(_statData.maxStamina, _statData.staminaRegenRate);


            _playerInput = GetComponent<PlayerInput>();
            var combatHandler = GetComponent<AgentMeleeHitHandler2D>();
            _dashHandler = GetComponent<AgentDashHandler2D>();
            _wallDetector = GetComponent<WallDetector>();
            _dashHandler.Initialize(_motorData, _groundDetector, _wallDetector);
            var impactHandler = GetComponent<AgentImpactHandler>();
            impactHandler.Initialize(motor, _motorData.knockbackForce);
            _attackHandler.Initialize(_groundDetector, Stamina, motor, _playerInput, playerAnimator, combatHandler);

            _states = new PlayerStateFactory().CreateStates(
                new PlayerStateFactoryData
                {
                    PlayerAnimator = playerAnimator,
                    Motor = motor,
                    MovementHandler = movement,
                    MovementInput = _playerInput,
                    CombatInput = _playerInput,
                    Health = this.Health,
                    GroundDetector = _groundDetector,
                    JumpInput = _playerInput,
                    DashInput = _playerInput,
                    DashHandler = _dashHandler,
                    AttackHandler = _attackHandler,
                    AnimationEventSource = this,
                    AttackStarter = _attackHandler,
                }
            );
        }

        protected override void Start()
        {
            base.Start();
            ChangeState(typeof(GroundedState));
            IsReady = _currentState is GroundedState;
        }

        protected override void FixedUpdate() => _groundDetector.UpdateGroundedStatus();

        /// <summary>현재 State 종료 후 개체별 공격 SO 복제본 제거.</summary>
        protected override void OnDestroy()
        {
            base.OnDestroy();
            _attackHandler.Dispose();
        }

        #region State Animation Event
        public override void OnDeathFinished()
        {
            Managers.Instance.AdventureRun.FailRun();
        }
        #endregion

    }
}
