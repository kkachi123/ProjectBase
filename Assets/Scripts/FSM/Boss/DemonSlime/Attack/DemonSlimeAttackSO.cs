namespace ProjectRE
{
    using UnityEngine;

    public abstract class DemonSlimeAttackSO : ScriptableObject, IAttackDataSource
    {
        [SerializeField, Min(0f)] private float _maxDistance;
        [SerializeField, Min(0f)] private float _recoveryDuration;
        [SerializeField, Min(0f)] private float _cooldown;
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

        internal void Begin(float targetX, float direction)
        {
            IsComplete = false;
            Context.Motor.Move(Vector2.right * direction, 0f);
            Context.HitHandler.SetPreviewData(Hit);
            OnBegin(targetX, direction);
        }

        protected virtual void OnBegin(float targetX, float direction) { }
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
        private readonly Rect _arena;

        public DemonSlimeAttackContext(Transform owner, Collider2D body, GroundedMotor2D motor,
            GroundDetector ground, AgentMeleeHitHandler2D hitHandler, DemonSlimeAnimator animator,
            Rect arena, LayerMask terrainLayers)
        {
            Owner = owner;
            Body = body;
            Motor = motor;
            Ground = ground;
            HitHandler = hitHandler;
            Animator = animator;
            _arena = arena;
            TerrainFilter = new ContactFilter2D { useLayerMask = true, layerMask = terrainLayers };
        }

        public float ClampX(float x)
        {
            float halfWidth = Body.bounds.extents.x;
            return Mathf.Clamp(x, _arena.xMin + halfWidth, _arena.xMax - halfWidth);
        }
    }
}
