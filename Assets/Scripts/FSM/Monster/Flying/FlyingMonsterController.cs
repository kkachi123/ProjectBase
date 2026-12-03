namespace ProjectRE
{
    using UnityEngine;

    /// <summary>비행 Monster 대상 갱신과 FSM 초기화.</summary>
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

        // 전이·이동 정리 후 대기 중인 넉백 적용.
        protected override void Update()
        {
            base.Update();
            if (_currentState is HitState && !Health.IsDead.Value) _impact.ApplyPending();
            else _impact.Clear();
        }

        // 공격·후퇴 상태의 고정 물리 갱신.
        protected override void FixedUpdate()
        {
            if (Health.IsDead.Value || _impact.HasPending) return;
            if (_currentState is FlyingMonsterAttackState attack) attack.FixedExecute(Time.fixedDeltaTime);
            else if (_currentState is FlyingRetreatState retreat) retreat.FixedExecute(Time.fixedDeltaTime);
        }

        public override void OnAnimationEvent(AnimEventType type, int intParameter = 0)
        {
            if (type == AnimEventType.End && _currentState is FlyingMonsterAttackState attack)
            {
                attack.OnAnimationEnd();
                return;
            }
            base.OnAnimationEvent(type, intParameter);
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
