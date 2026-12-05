namespace ProjectRE
{
    using UnityEngine;

    /// <summary>데몬 슬라임 공격이 공유하는 방향 정렬·사각형 타격·중단 정리.</summary>
    public abstract class DemonSlimeAttackSO : BossAttackSO, IAttackDataSource
    {
        [Header("타격 판정")]
        [SerializeField] private AttackData _hit;

        string IAttackDataSource.AttackDataFieldName => nameof(_hit);
        AttackBoxOffsetMode IAttackDataSource.BoxOffsetMode => AttackBoxOffsetMode.MirrorHorizontal;

        private protected DemonSlimeAttackContext Context { get; private set; }

        internal void Initialize(DemonSlimeAttackContext context) => Context = context;

        protected sealed override void OnBegin(float direction)
        {
            Context.Motor.Move(Vector2.right * direction, 0f);
            Context.HitHandler.SetPreviewData(_hit);
            OnPrepare();
        }

        protected virtual void OnPrepare() { }

        /// <summary>한 번만 타격을 실행하고 회복 가능한 상태로 전환.</summary>
        protected void Finish(bool applyDamage)
        {
            if (!TryComplete())
                return;

            Context.Motor.StopHorizontal();
            if (applyDamage)
                Context.HitHandler.PerformAttack(_hit);
        }

        internal override void End()
        {
            Context.Motor.StopHorizontal();
            Context.HitHandler.ClearPreview();
            Context.Animator.SetJumpAirborne(false);
        }
    }

    /// <summary>데몬 슬라임 Animation Clip의 OnAnimationOnFrame 정수 인자와 일치하는 값.</summary>
    internal enum DemonSlimeAnimationCue
    {
        CleaveHit = 1,
        JumpLaunch = 2,
        StaggerEnd = 3,
        DeathEnd = 4
    }

    /// <summary>전략의 실행 복제본에만 주입하는 데몬 슬라임 개체의 부품 참조.</summary>
    internal sealed class DemonSlimeAttackContext
    {
        public Transform Owner { get; }
        public Collider2D Body { get; }
        public GroundedMotor2D Motor { get; }
        public GroundDetector Ground { get; }
        public AgentMeleeHitHandler2D HitHandler { get; }
        public DemonSlimeAnimator Animator { get; }
        public BossEncounter Encounter { get; }

        public DemonSlimeAttackContext(Transform owner, Collider2D body, GroundedMotor2D motor,
            GroundDetector ground, AgentMeleeHitHandler2D hitHandler, DemonSlimeAnimator animator,
            BossEncounter encounter)
        {
            Owner = owner;
            Body = body;
            Motor = motor;
            Ground = ground;
            HitHandler = hitHandler;
            Animator = animator;
            Encounter = encounter;
        }
    }
}
