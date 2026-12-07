namespace ProjectRE
{
    using UnityEngine;

    /// <summary>지상 보스의 방향 정렬·사각형 타격·중단 정리.</summary>
    public abstract class GroundedBossBoxAttackSO : BossAttackSO, IAttackBoxSource
    {
        AttackBoxOffsetMode IAttackBoxSource.BoxOffsetMode => AttackBoxOffsetMode.MirrorHorizontal;

        protected AgentMeleeHitHandler2D HitHandler { get; private set; }
        protected GroundedMotor2D Motor { get; private set; }
        private AttackRangeIndicator2D _rangeIndicator;

        internal sealed override bool CanEquip(BossAttackContext context) => context is GroundedBossAttackContext;

        internal sealed override void Initialize(BossAttackContext context)
        {
            var grounded = (GroundedBossAttackContext)context;
            Motor = grounded.Motor;
            HitHandler = grounded.HitHandler;
            _rangeIndicator = grounded.RangeIndicator;
            InitializeGrounded(grounded);
        }

        private protected virtual void InitializeGrounded(GroundedBossAttackContext context) { }

        protected sealed override void OnBegin(float direction)
        {
            Motor.Move(Vector2.right * direction, 0f);
            HitHandler.SetPreviewData(FirstHit);
            OnPrepare();
        }

        protected virtual void OnPrepare() { }

        protected void ApplyHit() => HitHandler.PerformAttack(FirstHit);

        protected void ShowHitWarning(float duration)
        {
            if (_rangeIndicator == null || FirstHit is not AttackHitData hit)
                return;

            HitHandler.GetHitBox(hit, out Vector2 center, out Vector2 size);
            _rangeIndicator.ShowProgressBox(center, size, duration);
        }

        protected void HideHitWarning()
        {
            if (_rangeIndicator != null)
                _rangeIndicator.Hide();
        }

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
            HitHandler.ClearPreview();
            HideHitWarning();
        }
    }
}
