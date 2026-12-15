namespace ProjectRE
{
    using UnityEngine;

    /// <summary>지상 보스의 방향 정렬·사각형 타격·중단 정리.</summary>
    public abstract class GroundedBossBoxAttackSO : BossAttackSO, IAttackBoxSource
    {
        [Tooltip("사각형 타격을 적용하는 순간 재생합니다. 적중 여부와 관계없이 납니다.")]
        [SerializeField] private SoundCue _impactSound;

        AttackBoxOffsetMode IAttackBoxSource.BoxOffsetMode => AttackBoxOffsetMode.MirrorHorizontal;

        protected AgentMeleeHitHandler2D HitHandler { get; private set; }
        protected GroundedMotor2D Motor { get; private set; }
        private AttackRangeIndicator2D _rangeIndicator;
        private bool _hitApplied;

        internal sealed override bool CanEquip(BossAttackContext context) => context is GroundedBossAttackContext;

        private protected sealed override void OnInitialize(BossAttackContext context)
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
            _hitApplied = false;
            OnPrepare();
        }

        protected virtual void OnPrepare() { }

        protected void ApplyHit()
        {
            HitHandler.PerformAttack(FirstHit);
            PlayImpactSound();
        }

        /// <summary>이번 공격에서 아직 타격하지 않았고 완료 전이면 사각형 타격을 한 번 적용한다.</summary>
        /// <returns>이번 호출에서 타격을 적용했으면 true.</returns>
        protected bool TryApplyHitOnce(float knockbackMultiplier = 1f, bool pushHorizontally = false)
        {
            if (_hitApplied || IsComplete)
                return false;

            _hitApplied = true;
            HitHandler.PerformAttack(FirstHit, knockbackMultiplier, pushHorizontally);
            PlayImpactSound();
            return true;
        }

        // 보스방 Scene을 Managers 없이 직접 Play하면 사운드 관리자가 없다.
        private void PlayImpactSound()
        {
            if (Managers.Instance == null) return;

            Managers.Instance.Sound.Play(_impactSound);
        }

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

        public override void End()
        {
            Motor.StopHorizontal();
            HitHandler.ClearPreview();
            HideHitWarning();
        }
    }
}
