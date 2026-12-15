namespace ProjectRE
{
    using UnityEngine;

    /// <summary>내려찍기 타격과 검기 경고·발사 시점을 처리한다.</summary>
    [CreateAssetMenu(menuName = "Boss/Grounded/Sword Wave")]
    public sealed class GroundedBossSwordWaveSO : GroundedBossBoxAttackSO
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

        // 내려찍기와 함께 검기를 발사하고 두 경고를 거둔다.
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
