namespace ProjectRE
{
    using UnityEngine;

    [RequireComponent(typeof(DemonSlimeAnimator), typeof(GroundedMotor2D), typeof(GroundDetector))]
    [RequireComponent(typeof(AgentMeleeHitHandler2D), typeof(Collider2D), typeof(DemonSlimeEncounter))]
    [RequireComponent(typeof(DemonSlimeAttackHandler))]
    public sealed class DemonSlimeController : AgentController
    {
        [Header("이동")]
        [SerializeField, Tooltip("플레이어에게 걸어서 접근할 때 사용하는 이동 설정입니다.")]
        private GroundedMotorData _motorData;

        private DemonSlimeAttackHandler _attack;
        private DemonSlimeAnimator _animator;
        private GroundDetector _ground;
        private GroundedMovementHandler2D _movement;
        private DemonSlimeEncounter _encounter;
        private DemonSlimeDamageFeedback _damageFeedback;
        private bool _started;

        protected override void Awake()
        {
            base.Awake();
            _attack = GetComponent<DemonSlimeAttackHandler>();
            _animator = GetComponent<DemonSlimeAnimator>();
            _animator.Initialize();
            _ground = GetComponent<GroundDetector>();
            _damageFeedback = GetComponentInChildren<DemonSlimeDamageFeedback>(true);
            _damageFeedback.Initialize(Health);
        }

        /// <summary>최초 위치로 전투 구역을 고정하고 실행 전략과 FSM을 초기화.</summary>
        protected override void Start()
        {
            var motor = GetComponent<GroundedMotor2D>();
            var body = GetComponent<Collider2D>();
            _encounter = GetComponent<DemonSlimeEncounter>();
            _encounter.Initialize(body);
            _movement = new GroundedMovementHandler2D(motor, _motorData);
            _attack.Initialize(new DemonSlimeAttackContext(transform, body, motor, _ground,
                GetComponent<AgentMeleeHitHandler2D>(), _animator, _encounter));
            _states = new DemonSlimeStateFactory().CreateStates(new DemonSlimeStateData(_animator)
            {
                Owner = transform,
                Ground = _ground,
                MotorData = _motorData,
                Encounter = _encounter,
                Movement = _movement,
                Attack = _attack,
                Health = Health,
                AnimationEventSource = this
            });
            base.Start();
            _started = true;
            Activate();
        }

        private void OnEnable()
        {
            if (_started)
                Activate();
        }

        private void Activate()
        {
            _encounter.BindPlayer(ScenePlayerManager.Instance?.Player);
            _damageFeedback.enabled = true;
            _animator.SetDeath(false);
            ChangeState(Health.IsDead.Value ? typeof(DeathState) : typeof(DemonSlimeIdleState));
        }

        protected override void FixedUpdate()
        {
            _ground.UpdateGroundedStatus();
            if (_currentState is DemonSlimeAttackState attack && !Health.IsDead.Value && _encounter.HasLivingPlayer)
                attack.FixedExecute(Time.fixedDeltaTime);
        }

        /// <summary>현재 상태와 보스 전용 이벤트 번호를 확인한 뒤 전달.</summary>
        public override void OnAnimationEvent(AnimEventType type, int intParameter = 0)
        {
            if (type != AnimEventType.OnFrame)
                return;

            switch ((DemonSlimeAnimationCue)intParameter)
            {
                case DemonSlimeAnimationCue.StaggerEnd:
                    if (_currentState is HitState && !Health.IsDead.Value)
                        base.OnAnimationEvent(AnimEventType.End);
                    break;
                case DemonSlimeAnimationCue.DeathEnd:
                    if (_currentState is DeathState)
                        base.OnAnimationEvent(AnimEventType.End);
                    break;
                default:
                    if (_currentState is DemonSlimeAttackState attack && !Health.IsDead.Value && _encounter.HasLivingPlayer)
                        attack.OnAttackFrame(intParameter);
                    break;
            }
        }

        public override void OnDeathFinished() => Destroy(gameObject);

        private void OnDisable()
        {
            if (!_started)
                return;

            var exitingState = _currentState;
            _currentState = null;
            exitingState?.Exit();
            _movement.Stop();
            _damageFeedback.enabled = false;
        }

        protected override void OnDestroy()
        {
            base.OnDestroy();
            _attack.Dispose();
        }

    }

    internal enum DemonSlimeAnimationCue
    {
        CleaveHit = 1,
        JumpLaunch = 2,
        StaggerEnd = 3,
        DeathEnd = 4
    }
}
