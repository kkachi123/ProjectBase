namespace ProjectRE
{
    using UnityEngine;

    /// <summary>타격 프레임에서 사각형 피해를 적용하고 모션 종료에서 공격을 완료한다.</summary>
    [CreateAssetMenu(menuName = "Boss/Grounded/Cleave")]
    public sealed class GroundedBossCleaveSO : GroundedBossBoxAttackSO
    {
        private bool _hitApplied;

        protected override void OnPrepare() => _hitApplied = false;

        public override void OnFrame(int parameter)
        {
            if (!_hitApplied && !IsComplete)
            {
                _hitApplied = true;
                ApplyHit();
            }
        }

        public override void OnAnimationEnd() => TryComplete();
    }
}
