namespace ProjectRE
{
    using UnityEngine;

    /// <summary>비행 부품과 Factory를 연결하고 공격·후퇴의 물리 갱신을 실행한다.</summary>
    [RequireComponent(typeof(FlyingMonsterAnimator), typeof(PlayerDetector), typeof(FlyingMonsterImpactHandler))]
    [RequireComponent(typeof(FlyingMonsterAttackHandler))]
    [RequireComponent(typeof(FlyingMotor2D))]
    public sealed class FlyingMonsterSetup : MonsterSetup
    {
        [SerializeField] private FlyingMotorData _motorData;
        [SerializeField] private FlyingMonsterBehaviorDataSO _behaviorData;
        private FlyingMonsterAttackHandler _attackHandler;
        private FlyingMonsterAnimator _animator;
        private FlyingMonsterImpactHandler _impact;
        private FlyingMonsterTargetHandler _target;
        private FlyingMotor2D _flyingMotor;
        private FlyingMovementHandler2D _movementHandler;

        internal override void Prepare()
        {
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
        internal override MonsterRuntime Build(Health health, IAnimationEventSource animationEvents)
        {
            _attackHandler.Initialize(transform, _flyingMotor, _movementHandler, _animator, _target);
            var states = new FlyingMonsterStateFactory().CreateStates(new FlyingMonsterStateData
            {
                Owner = transform,
                Home = transform.position,
                Behavior = _behaviorData,
                Target = _target,
                Attack = _attackHandler,
                MovementHandler = _movementHandler,
                MoveSpeed = _motorData.flyMoveSpeed,
                Animator = _animator,
                Health = health,
                AnimationEventSource = animationEvents
            });
            return new MonsterRuntime
            {
                States = states,
                Target = _target,
                Movement = _movementHandler,
                Attack = _attackHandler,
                PatrolWaitState = typeof(FlyingPatrolWaitState),
                ChaseState = typeof(FlyingChaseState)
            };
        }

        // 먼저 이전 State를 종료한다. 이후 넉백을 적용해야 이동 정지가 넉백 속도를 덮어쓰지 않는다.
        internal override void AfterStateUpdate(AgentStateBase state, bool isDead)
        {
            if (state is HitState && !isDead) _impact.ApplyPending();
            else _impact.Clear();
        }

        internal override void FixedTick(AgentStateBase state, bool isDead)
        {
            // 피격 전이 대기 중에는 기존 공격이나 후퇴의 이동을 건너뛴다.
            if (isDead || _impact.HasPending) return;
            if (state is FlyingMonsterAttackState attack) attack.FixedExecute(Time.fixedDeltaTime);
            else if (state is FlyingRetreatState retreat) retreat.FixedExecute(Time.fixedDeltaTime);
        }

        internal override void ClearPendingMotion() => _impact.Clear();
    }
}
