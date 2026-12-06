namespace ProjectRE
{
    using UnityEngine;

    /// <summary>지상 보스의 방향 정렬·사각형 타격·중단 정리.</summary>
    public abstract class GroundedBossBoxAttackSO : BossAttackSO, IAttackBoxSource
    {
        AttackBoxOffsetMode IAttackBoxSource.BoxOffsetMode => AttackBoxOffsetMode.MirrorHorizontal;

        private AgentMeleeHitHandler2D _hitHandler;
        protected GroundedMotor2D Motor { get; private set; }

        internal sealed override bool CanEquip(BossAttackContext context) => context is GroundedBossAttackContext;

        internal sealed override void Initialize(BossAttackContext context)
        {
            var grounded = (GroundedBossAttackContext)context;
            Motor = grounded.Motor;
            _hitHandler = grounded.HitHandler;
            InitializeGrounded(grounded);
        }

        private protected virtual void InitializeGrounded(GroundedBossAttackContext context) { }

        protected sealed override void OnBegin(float direction)
        {
            Motor.Move(Vector2.right * direction, 0f);
            _hitHandler.SetPreviewData(FirstHit);
            OnPrepare();
        }

        protected virtual void OnPrepare() { }

        protected void ApplyHit() => _hitHandler.PerformAttack(FirstHit);

        /// <summary>한 번만 타격을 실행하고 회복 가능한 상태로 전환.</summary>
        protected void Finish(bool applyDamage)
        {
            if (!TryComplete())
                return;

            Motor.StopHorizontal();
            if (applyDamage)
                ApplyHit();
        }

        public override void End()
        {
            Motor.StopHorizontal();
            _hitHandler.ClearPreview();
        }
    }
}
