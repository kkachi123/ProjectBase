namespace ProjectRE
{
    using UnityEngine;

    public abstract class DemonSlimeAttackSO : ScriptableObject, IAttackDataSource
    {
        [Header("공격 발동과 회복")]
        [Tooltip("이 공격을 선택할 수 있는 최대 수평 거리입니다. 점프 착지 목표는 도약 시 별도로 정합니다.")]
        [SerializeField, Min(0f)] private float _maxDistance;
        [Tooltip("공격 완료 후 경직될 수 있는 회복 상태의 지속 시간(초)입니다.")]
        [SerializeField, Min(0f)] private float _recoveryDuration;
        [Tooltip("회복 상태에 들어간 순간부터 이 공격을 다시 선택하기까지의 시간(초)입니다.")]
        [SerializeField, Min(0f)] private float _cooldown;
        [Header("타격 판정")]
        [SerializeField] private AttackData _hit;

        string IAttackDataSource.AttackDataFieldName => nameof(_hit);
        AttackBoxOffsetMode IAttackDataSource.BoxOffsetMode => AttackBoxOffsetMode.MirrorHorizontal;

        protected AttackData Hit => _hit;
        private protected DemonSlimeAttackContext Context { get; private set; }
        internal float MaxDistance => _maxDistance;
        internal float RecoveryDuration => _recoveryDuration;
        internal float Cooldown => _cooldown;
        internal bool IsComplete { get; private set; }

        internal void Initialize(DemonSlimeAttackContext context) => Context = context;

        internal void Begin(float direction)
        {
            IsComplete = false;
            Context.Motor.Move(Vector2.right * direction, 0f);
            Context.HitHandler.SetPreviewData(Hit);
            OnBegin();
        }

        protected virtual void OnBegin() { }
        internal abstract void OnFrame(DemonSlimeAnimationCue cue);
        internal virtual void FixedExecute(float deltaTime) { }

        /// <summary>한 번만 타격을 실행하고 회복 가능한 상태로 전환.</summary>
        protected void Finish(bool applyDamage)
        {
            if (IsComplete)
                return;

            IsComplete = true;
            Context.Motor.StopHorizontal();
            if (applyDamage)
                Context.HitHandler.PerformAttack(Hit);
        }

        internal void End()
        {
            Context.Motor.StopHorizontal();
            Context.HitHandler.ClearPreview();
            Context.Animator.SetJumpAirborne(false);
        }
    }

    internal sealed class DemonSlimeAttackContext
    {
        public Transform Owner { get; }
        public Collider2D Body { get; }
        public GroundedMotor2D Motor { get; }
        public GroundDetector Ground { get; }
        public AgentMeleeHitHandler2D HitHandler { get; }
        public DemonSlimeAnimator Animator { get; }
        public ContactFilter2D TerrainFilter { get; }
        public DemonSlimeEncounter Encounter { get; }

        public DemonSlimeAttackContext(Transform owner, Collider2D body, GroundedMotor2D motor,
            GroundDetector ground, AgentMeleeHitHandler2D hitHandler, DemonSlimeAnimator animator,
            DemonSlimeEncounter encounter, LayerMask terrainLayers)
        {
            Owner = owner;
            Body = body;
            Motor = motor;
            Ground = ground;
            HitHandler = hitHandler;
            Animator = animator;
            Encounter = encounter;
            TerrainFilter = new ContactFilter2D { useLayerMask = true, layerMask = terrainLayers };
        }
    }
}
