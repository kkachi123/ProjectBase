namespace ProjectRE
{
    using UnityEngine;

    /// <summary>포효 프레임에 사각형 타격을 한 번 적용하고 공격 종료까지 범위 표시를 유지한다.</summary>
    [CreateAssetMenu(menuName = "Boss/Grounded/Howling")]
    public sealed class GroundedBossHowlingSO : GroundedBossBoxAttackSO
    {
        [SerializeField, Min(0f), Tooltip("준비 모션 시작부터 포효 타격까지의 재생 시간입니다.")]
        private float _warningDuration = 0.91f;
        [SerializeField, Min(0f), Tooltip("포효가 적중했을 때 피격 대상의 기본 넉백에 곱하는 값입니다.")]
        private float _knockbackMultiplier = 1f;

        private bool _hitApplied;

        protected override void OnPrepare()
        {
            _hitApplied = false;
            ShowHitWarning(_warningDuration);
        }

        public override void OnFrame(int parameter)
        {
            if (_hitApplied || IsComplete)
                return;

            _hitApplied = true;
            HitHandler.PerformAttack(FirstHit, _knockbackMultiplier, pushHorizontally: true);
        }

        public override void OnAnimationEnd() => TryComplete();
    }
}
