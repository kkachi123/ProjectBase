namespace ProjectRE
{
    using System.Collections.Generic;
    using UnityEngine;
    [RequireComponent(typeof(AgentImpactHandler))]
    [RequireComponent(typeof(PlayerAnimator))]
    [RequireComponent(typeof(PlayerInput), typeof(AgentMeleeHitHandler2D))]
    [RequireComponent(typeof(AgentDashHandler2D), typeof(WallDetector))]
    /// <summary>
    /// Player 전용 컴포넌트·공격 Handler·FSM 초기화.
    /// </summary>
    public class PlayerController : GroundedAgentController, IAttackLoadoutSource
    {

        [SerializeField] private PlayerMotorData _motorData;
        [SerializeField] private PlayerAttackHandler _attackHandler = new();
        protected override GroundedMotorData MovementData => _motorData;

        public Stamina Stamina { get; private set; }
        public bool IsReady { get; private set; }

        private PlayerInput _playerInput;
        private AgentDashHandler2D _dashHandler;
        private WallDetector _wallDetector;

        IEnumerable<(ScriptableObject Asset, string Label)> IAttackLoadoutSource.GetEquippedAttacks()
            => _attackHandler.GetEquippedAttacks();

        protected override void Awake()
        {
            base.Awake();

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
            impactHandler.Initialize(_groundedMotor, _motorData.knockbackForce);
            _attackHandler.Initialize(_groundDetector, Stamina, _groundedMotor, _playerInput, playerAnimator, combatHandler);

            _states = new PlayerStateFactory().CreateStates(
                new PlayerStateFactoryData
                {
                    PlayerAnimator = playerAnimator,
                    Motor = _groundedMotor,
                    MovementHandler = _movementHandler,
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
