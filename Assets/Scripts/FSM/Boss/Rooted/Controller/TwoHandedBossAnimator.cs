namespace ProjectRE
{
    using UnityEngine;

    /// <summary>공통 보스 모션 값에 어느 손으로 치는지를 더한다.</summary>
    public sealed class TwoHandedBossAnimator : BossAnimator
    {
        private int _rightHand;

        public override void Initialize()
        {
            base.Initialize();
            _rightHand = Animator.StringToHash(((TwoHandedBossAnimationDataSO)_animationData).IsRightHandBool);
        }

        // 화면 오른쪽 손으로 치면 true, 왼쪽 손이면 false.
        public void SetRightHand(bool value) => _anim.SetBool(_rightHand, value);
    }
}
