namespace ProjectRE
{
    using UnityEngine;

    [RequireComponent(typeof(GroundedMonsterAnimator), typeof(AgentMeleeHitHandler2D), typeof(GroundedMonsterAttackHandler))]
    [RequireComponent(typeof(GroundDetector), typeof(GroundedMotor2D), typeof(PlayerDetector))]
    /// <summary>지상 부품을 초기화하고 전용 Factory로 FSM을 구성한다. Player 연결 수명은 MonsterController가 관리한다.</summary>
    public class GroundedMonsterController : MonsterController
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

        protected override void Awake()
        {
            base.Awake();
            _attackHandler = GetComponent<GroundedMonsterAttackHandler>();
            _monsterAnimator = GetComponent<GroundedMonsterAnimator>();
            _monsterAnimator.Initialize();
            _groundDetector = GetComponent<GroundDetector>();
            _motor = GetComponent<GroundedMotor2D>();
            _movement = new GroundedMovementHandler2D(_motor, _motorData);
            _combatHandler = GetComponent<AgentMeleeHitHandler2D>();
            _detector = GetComponent<PlayerDetector>();
            _bodyCollider = GetComponent<Collider2D>();
        }

        /// <summary>대상 유무와 무관하게 최초 위치·전략·FSM 구성 후 Player 연결.</summary>
        protected override void Start()
        {
            var target = new GroundedMonsterTargetHandler(_detector, _bodyCollider, _behaviorData.MaxTargetHeightDifference);
            _attackHandler.Initialize(_motor, _movement, target, _monsterAnimator, _combatHandler, _behaviorData.ArrivalDistance);
            _states = new GroundedMonsterStateFactory().CreateStates(new GroundedMonsterStateFactoryData
            {
                Owner = transform,
                HomeX = transform.position.x,
                GroundedMonsterAnimator = _monsterAnimator,
                Motor = _motor,
                MovementHandler = _movement,
                BehaviorData = _behaviorData,
                Target = target,
                Attack = _attackHandler,
                Health = Health,
                AnimationEventSource = this
            });
            StartMonster(target, _movement, typeof(GroundedMonsterPatrolWaitState), typeof(GroundedMonsterChaseState));
        }

        protected override void FixedUpdate() => _groundDetector.UpdateGroundedStatus();

        /// <summary>현재 State 종료 후 개체별 공격 SO 복제본 제거.</summary>
        protected override void OnDestroy()
        {
            base.OnDestroy();
            _attackHandler.Dispose();
        }

    }
}
