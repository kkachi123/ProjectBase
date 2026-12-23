namespace ProjectRE
{
    using UnityEngine;

    public sealed class GroundedBossAnimator : AgentAnimator, ICombatAnimation
    {
        private static readonly int Attacking = Animator.StringToHash("IsAttack");
        private static readonly int AttackType = Animator.StringToHash("AttackType");
        private static readonly int JumpAirborne = Animator.StringToHash("IsJumpAirborne");
        private static readonly int TravelLanding = Animator.StringToHash("IsTravelLanding");

        /// <summary>공격과 그로기 모션에서 대기로 완전히 복귀했는지 확인한다.</summary>
        internal bool CanStartAttack => !_anim.IsInTransition(0) && _anim.GetCurrentAnimatorStateInfo(0).IsName("Idle");

        public void SetAttack(bool value) => _anim.SetBool(Attacking, value);
        public void SetAttackType(int type) => _anim.SetInteger(AttackType, type);
        public void SetJumpAirborne(bool value) => _anim.SetBool(JumpAirborne, value);
        public void SetTravelLanding(bool value) => _anim.SetBool(TravelLanding, value);
    }
}
