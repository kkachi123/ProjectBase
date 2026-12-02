namespace ProjectRE
{
    using System.Collections.Generic;
    using UnityEngine;

    [RequireComponent(typeof(DemonSlimeAnimator), typeof(GroundedMotor2D), typeof(GroundDetector))]
    [RequireComponent(typeof(AgentMeleeHitHandler2D), typeof(Collider2D))]
    public sealed class DemonSlimeController : AgentController, IAttackLoadoutSource
    {
        [SerializeField] private GroundedMotorData _motorData;
        [SerializeField] private SpriteRenderer _sprite;
        [SerializeField] private LayerMask _terrainLayers;
        [SerializeField] private Vector2 _arenaOffset = new(0f, 2f);
        [SerializeField] private Vector2 _arenaSize = new(12f, 6f);
        [SerializeField] private DemonSlimeAttackHandler _attack = new();

        private DemonSlimeAnimator _animator;
        private GroundDetector _ground;
        private GroundedMovementHandler2D _movement;
        private DemonSlimeEncounter _encounter;
        private DemonSlimeDamageFeedback _damageFeedback;
        private bool _started;

        IEnumerable<(ScriptableObject Asset, string Label)> IAttackLoadoutSource.GetEquippedAttacks()
            => _attack.GetEquippedAttacks();

        protected override void Awake()
        {
            base.Awake();
            _animator = GetComponent<DemonSlimeAnimator>();
            _animator.Initialize();
            _ground = GetComponent<GroundDetector>();
            _damageFeedback = new DemonSlimeDamageFeedback(_sprite, Health);
        }

        /// <summary>최초 위치로 전투 구역을 고정하고 실행 전략과 FSM을 초기화.</summary>
        protected override void Start()
        {
            var motor = GetComponent<GroundedMotor2D>();
            var body = GetComponent<Collider2D>();
            _encounter = new DemonSlimeEncounter(GetArena(), body);
            _movement = new GroundedMovementHandler2D(motor, _motorData);
            _attack.Initialize(new DemonSlimeAttackContext(transform, body, motor, _ground,
                GetComponent<AgentMeleeHitHandler2D>(), _animator, _encounter, _terrainLayers));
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
            _damageFeedback.Enable();
            _animator.SetDeath(false);
            ChangeState(Health.IsDead.Value ? typeof(DeathState) : typeof(DemonSlimeIdleState));
        }

        protected override void Update()
        {
            _damageFeedback.Tick();
            base.Update();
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
            _damageFeedback.Disable();
        }

        protected override void OnDestroy()
        {
            base.OnDestroy();
            _attack.Dispose();
        }

        private Rect GetArena() => new((Vector2)transform.position + _arenaOffset - _arenaSize * 0.5f, _arenaSize);

#if UNITY_EDITOR
        private void OnDrawGizmosSelected()
        {
            Color oldColor = Gizmos.color;
            Rect arena = _started ? _encounter.Arena : GetArena();
            Gizmos.color = Color.yellow;
            Gizmos.DrawWireCube(new Vector3(arena.center.x, arena.center.y, transform.position.z), arena.size);

            Gizmos.color = Color.cyan;
            Vector3 center = transform.position;
            center.y = GetComponent<Collider2D>().bounds.max.y + 0.25f;
            float handleSize = UnityEditor.HandleUtility.GetHandleSize(center);
            foreach (var (label, maxDistance) in _attack.GetAttackRanges())
            {
                Vector3 offset = Vector3.right * maxDistance;
                Gizmos.DrawLine(center - offset, center + offset);
                UnityEditor.Handles.Label(center + offset + Vector3.right * (handleSize * 0.08f), $"{label} {maxDistance:0.##}");
                center.y += handleSize * 0.25f;
            }
            Gizmos.color = oldColor;
        }
#endif
    }

    internal enum DemonSlimeAnimationCue
    {
        CleaveHit = 1,
        JumpLaunch = 2,
        StaggerEnd = 3,
        DeathEnd = 4
    }
}
