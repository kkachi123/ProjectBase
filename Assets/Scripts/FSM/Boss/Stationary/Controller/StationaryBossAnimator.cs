namespace ProjectRE
{
    using UnityEngine;

    /// <summary>걷지 않는 보스의 등장과 공격 안의 단계 모션 값을 전달한다.</summary>
    public sealed class StationaryBossAnimator : BossAnimator
    {
        private int _entered, _attackStep;

        // 보스 공통 값에 등장과 공격 단계 파라미터를 더한다.
        public override void Initialize()
        {
            base.Initialize();
            var data = (StationaryBossAnimationDataSO)_animationData;
            _entered = Animator.StringToHash(data.IsEnteredBool);
            _attackStep = Animator.StringToHash(data.AttackStepInt);
        }

        // 등장 전 모습에서 등장 모션으로 넘긴다.
        public void SetEntered(bool value) => _anim.SetBool(_entered, value);

        // 한 공격 안에서 다음 모션으로 넘긴다. 공격마다 0에서 시작한다.
        public void SetAttackStep(int step) => _anim.SetInteger(_attackStep, step);
    }
}
