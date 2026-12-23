namespace ProjectRE
{
    using UnityEngine;

    /// <summary>발사 경로를 경고하고 발사 프레임에 후속 공격을 실행한다. 타격 목록이 있으면 근접 타격도 한다.</summary>
    [CreateAssetMenu(menuName = "Boss/Grounded/Projectile")]
    public sealed class GroundedBossProjectileAttackSO : GroundedBossBoxAttackSO
    {
        private AttackRangeIndicator2D _pathIndicator;

        private protected override void InitializeGrounded(GroundedBossAttackContext context)
            => _pathIndicator = context.ProjectilePathIndicator;

        // 이번 공격의 두 발사 경로를 확정해 표시한다.
        protected override void OnPrepare()
        {
            if (FollowUpAttack is IBossFollowUpPathPreview preview)
                preview.PreparePaths(Motor.transform.position, AttackDirection, _pathIndicator);
        }

        // 근접 타격과 함께 투사체를 발사하고 두 경고를 거둔다.
        public override void OnFrame(int parameter)
        {
            if (!TryApplyHitOnce())
                return;

            ExecuteFollowUp();
            _pathIndicator.Hide();
        }

        public override void OnAnimationEnd() => TryComplete();

        // 타격 전에 취소된 경우에도 경고를 거둔다.
        public override void End()
        {
            _pathIndicator.Hide();
            base.End();
        }
    }
}
