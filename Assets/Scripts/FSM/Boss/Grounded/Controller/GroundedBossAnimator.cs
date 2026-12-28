namespace ProjectRE
{
    using UnityEngine;

    public sealed class GroundedBossAnimator : AgentAnimator, ICombatAnimation
    {
        private int _attacking, _attackType, _jumpAirborne, _travelLanding;

        // 공통 피격·사망 값과 지상 보스 전용 파라미터를 함께 등록한다.
        public override void Initialize()
        {
            base.Initialize();
            var data = (GroundedBossAnimationDataSO)_animationData;
            _attacking = Animator.StringToHash(data.IsAttackBool);
            _attackType = Animator.StringToHash(data.AttackTypeInt);
            _jumpAirborne = Animator.StringToHash(data.IsJumpAirborneBool);
            _travelLanding = Animator.StringToHash(data.IsTravelLandingBool);
        }

        /// <summary>공격과 그로기 모션에서 대기로 완전히 복귀했는지 확인한다.</summary>
        internal bool CanStartAttack => !_anim.IsInTransition(0) && _anim.GetCurrentAnimatorStateInfo(0).IsName("Idle");

        // 공격 모션을 켜거나 끈다.
        public void SetAttack(bool value) => _anim.SetBool(_attacking, value);
        // 예약한 공격의 모션 번호를 지정한다.
        public void SetAttackType(int type) => _anim.SetInteger(_attackType, type);
        // 도약 중 공중 모션을 전환한다.
        public void SetJumpAirborne(bool value) => _anim.SetBool(_jumpAirborne, value);
        // 이동 착지와 공격 착지를 구분한다.
        public void SetTravelLanding(bool value) => _anim.SetBool(_travelLanding, value);
    }
}
