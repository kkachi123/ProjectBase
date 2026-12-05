namespace ProjectRE
{
    using UnityEngine;

    /// <summary>비행 부품과 전용 FSM을 초기화하고 공격·후퇴의 물리 갱신과 넉백 적용 순서를 관리한다.</summary>
    [RequireComponent(typeof(FlyingMonsterAnimator), typeof(PlayerDetector), typeof(FlyingMonsterImpactHandler))]
    [RequireComponent(typeof(FlyingMonsterAttackHandler))]
    [RequireComponent(typeof(FlyingMotor2D))]
    public class FlyingMonsterController : MonsterController
    {
        [SerializeField] private FlyingMotorData _motorData;
        [SerializeField] private FlyingMonsterBehaviorDataSO _behaviorData;
        private FlyingMonsterAttackHandler _attackHandler;
        private FlyingMonsterAnimator _animator;
        private FlyingMonsterImpactHandler _impact;
        private FlyingMonsterTargetHandler _target;
        private FlyingMotor2D _flyingMotor;
        private FlyingMovementHandler2D _movementHandler;

        protected override void Awake()
        {
            base.Awake();
            _flyingMotor = GetComponent<FlyingMotor2D>();
            _movementHandler = new FlyingMovementHandler2D(_flyingMotor);
            _attackHandler = GetComponent<FlyingMonsterAttackHandler>();
            _animator = GetComponent<FlyingMonsterAnimator>();
            _animator.Initialize();
            _impact = GetComponent<FlyingMonsterImpactHandler>();
            _impact.Initialize(_flyingMotor, _motorData.knockbackForce);
            _target = new FlyingMonsterTargetHandler(GetComponent<PlayerDetector>());
        }

        // 최초 복귀 위치와 FSM 연결.
        protected override void Start()
        {
            _attackHandler.Initialize(transform, _flyingMotor, _movementHandler, _animator, _target);
            _states = new FlyingMonsterStateFactory().CreateStates(new FlyingMonsterStateData
            {
                Owner = transform,
                Home = transform.position,
                Behavior = _behaviorData,
                Target = _target,
                Attack = _attackHandler,
                MovementHandler = _movementHandler,
                MoveSpeed = _motorData.flyMoveSpeed,
                Animator = _animator,
                Health = Health,
                AnimationEventSource = this
            });
            StartMonster(_target, _movementHandler, typeof(FlyingPatrolWaitState), typeof(FlyingChaseState));
        }

        // 먼저 이전 State를 종료한다. 이후 넉백을 적용해야 이동 정지가 넉백 속도를 덮어쓰지 않는다.
        protected override void Update()
        {
            base.Update();
            if (_currentState is HitState && !Health.IsDead.Value) _impact.ApplyPending();
            else _impact.Clear();
        }

        // 공격·후퇴 상태의 고정 물리 갱신.
        protected override void FixedUpdate()
        {
            // 피격 전이 대기 중에는 기존 공격이나 후퇴의 이동을 건너뛴다.
            if (Health.IsDead.Value || _impact.HasPending) return;
            if (_currentState is FlyingMonsterAttackState attack) attack.FixedExecute(Time.fixedDeltaTime);
            else if (_currentState is FlyingRetreatState retreat) retreat.FixedExecute(Time.fixedDeltaTime);
        }

        protected override void OnDisable()
        {
            base.OnDisable();
            _impact.Clear();
        }

        protected override void OnDestroy()
        {
            base.OnDestroy();
            _attackHandler.Dispose();
        }
    }
}
