namespace ProjectRE
{
    using UnityEngine;

    /// <summary>모든 보스가 함께 쓰는 공격 모션 값을 전달하고 대기 복귀를 확인한다.</summary>
    public abstract class BossAnimator : AgentAnimator, ICombatAnimation
    {
        private int _attacking, _attackType;

        // 공통 피격·사망 값과 보스 공격 파라미터를 함께 등록한다.
        public override void Initialize()
        {
            base.Initialize();
            var data = (BossAnimationDataSO)_animationData;
            _attacking = Animator.StringToHash(data.IsAttackBool);
            _attackType = Animator.StringToHash(data.AttackTypeInt);
        }

        /// <summary>다른 모션에서 대기로 완전히 복귀했는지 확인한다.</summary>
        internal bool CanStartAttack => !_anim.IsInTransition(0) && _anim.GetCurrentAnimatorStateInfo(0).IsName("Idle");

        // 공격 모션을 켜거나 끈다.
        public void SetAttack(bool value) => _anim.SetBool(_attacking, value);
        // 예약한 공격의 모션 번호를 지정한다.
        public void SetAttackType(int type) => _anim.SetInteger(_attackType, type);
    }
}
