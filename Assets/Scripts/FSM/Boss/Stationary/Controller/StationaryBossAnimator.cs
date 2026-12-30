namespace ProjectRE
{
    using UnityEngine;

    /// <summary>걷지 않는 보스의 등장 모션 값을 전달한다.</summary>
    public sealed class StationaryBossAnimator : BossAnimator
    {
        private int _entered;

        // 보스 공통 값에 등장 파라미터를 더한다.
        public override void Initialize()
        {
            base.Initialize();
            _entered = Animator.StringToHash(((StationaryBossAnimationDataSO)_animationData).IsEnteredBool);
        }

        // 등장 전 모습에서 등장 모션으로 넘긴다.
        public void SetEntered(bool value) => _anim.SetBool(_entered, value);
    }
}
