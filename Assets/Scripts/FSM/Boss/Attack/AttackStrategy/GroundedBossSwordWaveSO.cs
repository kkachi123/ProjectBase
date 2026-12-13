namespace ProjectRE
{
    using UnityEngine;

    /// <summary>내려찍기 타격과 주 공격 중 두 전조의 표시 시점을 처리한다.</summary>
    [CreateAssetMenu(menuName = "Boss/Grounded/Sword Wave")]
    public sealed class GroundedBossSwordWaveSO : GroundedBossBoxAttackSO
    {
        [SerializeField, Min(0f), Tooltip("준비 모션 시작부터 내려찍기 타격까지의 재생 시간입니다.")]
        private float _warningDuration = 0.91f;

        private AttackRangeIndicator2D _pathIndicator;

        private protected override void InitializeGrounded(GroundedBossAttackContext context)
            => _pathIndicator = context.ProjectilePathIndicator;

        protected override void OnPrepare()
        {
            ShowHitWarning(_warningDuration);
            if (_pathIndicator != null && FollowUpAttack is IBossFollowUpPathPreview preview &&
                preview.TryGetPath(Motor.transform.position, AttackDirection,
                    out Vector2 center, out Vector2 size))
            {
                _pathIndicator.ShowFilledBox(center, size);
            }
        }

        public override void OnFrame(int parameter)
        {
            if (!TryApplyHitOnce())
                return;

            ExecuteFollowUp();
            HideHitWarning();
            HidePathWarning();
        }

        public override void OnAnimationEnd() => TryComplete();

        public override void End()
        {
            HidePathWarning();
            base.End();
        }

        private void HidePathWarning()
        {
            if (_pathIndicator != null)
                _pathIndicator.Hide();
        }
    }
}
