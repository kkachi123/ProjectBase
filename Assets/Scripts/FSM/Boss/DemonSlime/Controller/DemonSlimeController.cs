namespace ProjectRE
{
    using System;
    using System.Collections.Generic;
    using UniRx;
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

        private const float FlashDuration = 0.12f;
        private static readonly Color DamageTint = new(1f, 0.48f, 0.48f);

        private DemonSlimeAnimator _animator;
        private GroundDetector _ground;
        private GroundedMovementHandler2D _movement;
        private DemonSlimeAttackContext _attackContext;
        private PlayerController _player;
        private Rect _arena;
        private IDisposable _healthSubscription;
        private Color _originalColor;
        private float _observedHealth;
        private float _flashUntil;
        private bool _started;

        internal bool HasLivingPlayer => _player != null && _player.isActiveAndEnabled && !_player.Health.IsDead.Value;
        internal bool HasPlayerInArena => HasLivingPlayer && _arena.Contains(_player.transform.position);
        internal float PlayerX => _player.transform.position.x;

        IEnumerable<(ScriptableObject Asset, string Label)> IAttackLoadoutSource.GetEquippedAttacks()
            => _attack.GetEquippedAttacks();

        protected override void Awake()
        {
            base.Awake();
            _animator = GetComponent<DemonSlimeAnimator>();
            _animator.Initialize();
            _ground = GetComponent<GroundDetector>();
            _originalColor = _sprite.color;
        }

        /// <summary>최초 위치로 전투 구역을 고정하고 실행 전략과 FSM을 초기화.</summary>
        protected override void Start()
        {
            _arena = GetArena();
            var motor = GetComponent<GroundedMotor2D>();
            _movement = new GroundedMovementHandler2D(motor, _motorData);
            _attackContext = new DemonSlimeAttackContext(transform, GetComponent<Collider2D>(), motor, _ground,
                GetComponent<AgentMeleeHitHandler2D>(), _animator, _arena, _terrainLayers);
            _attack.Initialize(_attackContext);
            _states = new DemonSlimeStateFactory().CreateStates(new DemonSlimeStateData(_animator)
            {
                Boss = this,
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
            _player = ScenePlayerManager.Instance?.Player;
            _observedHealth = Health.CurrentHealth.Value;
            _healthSubscription = Health.CurrentHealth.Subscribe(ObserveDamage);
            _animator.SetDeath(false);
            ChangeState(Health.IsDead.Value ? typeof(DeathState) : typeof(DemonSlimeIdleState));
        }

        protected override void Update()
        {
            if (_flashUntil > 0f && Time.time >= _flashUntil)
            {
                _sprite.color = _originalColor;
                _flashUntil = 0f;
            }
            base.Update();
        }

        protected override void FixedUpdate()
        {
            _ground.UpdateGroundedStatus();
            if (!Health.IsDead.Value && HasLivingPlayer && _currentState is DemonSlimeAttackState attack)
                attack.FixedExecute(Time.fixedDeltaTime);
        }

        /// <summary>공격이 준비되면 플레이어 쪽으로 접근. 구역 경계에서 정지.</summary>
        internal bool ApproachPlayer()
        {
            if (!_ground.IsGrounded || !_attack.HasReadyAttack(Time.time))
            {
                _movement.Stop();
                return false;
            }

            float difference = _attackContext.ClampX(PlayerX) - transform.position.x;
            if (Mathf.Abs(difference) <= 0.05f)
            {
                _movement.Stop();
                return false;
            }

            float input = Mathf.Clamp(difference / (_motorData.moveSpeed * Time.fixedDeltaTime), -1f, 1f);
            _movement.HandleMove(new Vector2(input, 0f));
            return true;
        }

        internal bool TryPrepareAttack()
        {
            float now = Time.time;
            return _ground.IsGrounded && _attack.HasReadyAttack(now) && _attack.TryPrepareAttack(PlayerX, now);
        }

        /// <summary>체력 손실 표시와 회복 중 경직 요청.</summary>
        private void ObserveDamage(float health)
        {
            bool tookDamage = health < _observedHealth;
            _observedHealth = health;
            if (!tookDamage || health <= 0f)
                return;

            _sprite.color = _originalColor * DamageTint;
            _flashUntil = Time.time + FlashDuration;
            if (_currentState is DemonSlimeRecoveryState recovery)
                recovery.RequestStagger();
        }

        /// <summary>현재 상태와 보스 전용 이벤트 번호를 확인한 뒤 전달.</summary>
        public override void OnAnimationEvent(AnimEventType type, int intParameter = 0)
        {
            if (type != AnimEventType.OnFrame)
                return;

            switch ((DemonSlimeAnimationCue)intParameter)
            {
                case DemonSlimeAnimationCue.StaggerEnd when _currentState is HitState && !Health.IsDead.Value:
                case DemonSlimeAnimationCue.DeathEnd when _currentState is DeathState:
                    base.OnAnimationEvent(AnimEventType.End);
                    break;
                case DemonSlimeAnimationCue.CleaveHit or DemonSlimeAnimationCue.JumpLaunch
                    when !Health.IsDead.Value && HasLivingPlayer:
                    base.OnAnimationEvent(type, intParameter);
                    break;
            }
        }

        public override void OnDeathFinished() => Destroy(gameObject);

        private void OnDisable()
        {
            if (!_started)
                return;

            _healthSubscription.Dispose();
            var exitingState = _currentState;
            _currentState = null;
            exitingState?.Exit();
            _movement.Stop();
            _sprite.color = _originalColor;
            _flashUntil = 0f;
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
            Rect arena = _started ? _arena : GetArena();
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
