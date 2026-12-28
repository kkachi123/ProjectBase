namespace ProjectRE
{
    using UnityEngine;

    [RequireComponent(typeof(GroundedMonsterAnimator), typeof(AgentMeleeHitHandler2D), typeof(GroundedMonsterAttackHandler))]
    [RequireComponent(typeof(GroundDetector), typeof(GroundedMotor2D), typeof(PlayerDetector))]
    [RequireComponent(typeof(LedgeDetector), typeof(WallDetector))]
    /// <summary>지상 부품과 Factory를 연결하고 접지 상태를 갱신한다.</summary>
    public sealed class GroundedMonsterSetup : MonsterSetup
    {
        [SerializeField] private GroundedMotorData _motorData;
        [SerializeField] private GroundedMonsterBehaviorDataSO _behaviorData;
        private GroundedMonsterAttackHandler _attackHandler;

        private GroundedMonsterAnimator _monsterAnimator;
        private GroundedMotor2D _motor;
        private GroundedMovementHandler2D _movement;
        private GroundDetector _groundDetector;
        private AgentMeleeHitHandler2D _combatHandler;
        private PlayerDetector _detector;
        private Collider2D _bodyCollider;

        internal override void Prepare()
        {
            _attackHandler = GetComponent<GroundedMonsterAttackHandler>();
            _monsterAnimator = GetComponent<GroundedMonsterAnimator>();
            _monsterAnimator.Initialize();
            _groundDetector = GetComponent<GroundDetector>();
            _motor = GetComponent<GroundedMotor2D>();
            _movement = new GroundedMonsterMovementHandler2D(_motor, _motorData,
                GetComponent<LedgeDetector>(), GetComponent<WallDetector>());
            _combatHandler = GetComponent<AgentMeleeHitHandler2D>();
            _detector = GetComponent<PlayerDetector>();
            _bodyCollider = GetComponent<Collider2D>();
        }

        /// <summary>대상 유무와 무관하게 최초 위치·전략·FSM 구성 후 Player 연결.</summary>
        internal override MonsterRuntime Build(Health health, IAnimationEventSource animationEvents)
        {
            var target = new GroundedMonsterTargetHandler(_detector, _bodyCollider, _behaviorData.MaxTargetHeightDifference);
            _attackHandler.Initialize(_motor, _movement, target, _monsterAnimator, _combatHandler, _behaviorData.ArrivalDistance);
            var states = new GroundedMonsterStateFactory().CreateStates(new GroundedMonsterStateFactoryData
            {
                Owner = transform,
                HomeX = transform.position.x,
                GroundedMonsterAnimator = _monsterAnimator,
                Motor = _motor,
                MovementHandler = _movement,
                BehaviorData = _behaviorData,
                Target = target,
                Attack = _attackHandler,
                Health = health,
                AnimationEventSource = animationEvents
            });
            return new MonsterRuntime
            {
                States = states,
                Target = target,
                Movement = _movement,
                Attack = _attackHandler,
                PatrolWaitState = typeof(GroundedMonsterPatrolWaitState),
                ChaseState = typeof(GroundedMonsterChaseState)
            };
        }

        internal override void FixedTick(AgentStateBase state, bool isDead) => _groundDetector.UpdateGroundedStatus();
    }
}
