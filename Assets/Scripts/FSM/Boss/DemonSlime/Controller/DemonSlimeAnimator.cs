namespace ProjectRE
{
    using UnityEngine;

    public sealed class DemonSlimeAnimator : AgentAnimator, ICombatAnimation
    {
        private static readonly int Moving = Animator.StringToHash("IsMoving");
        private static readonly int Attacking = Animator.StringToHash("IsAttack");
        private static readonly int AttackType = Animator.StringToHash("AttackType");
        private static readonly int JumpAirborne = Animator.StringToHash("IsJumpAirborne");

        /// <summary>현재 상태와 전이 목적지가 공격 그룹 밖인지 확인한다.</summary>
        internal bool IsOutsideAttackGroup => !_anim.GetCurrentAnimatorStateInfo(0).IsTag("BossAttack") &&
            (!_anim.IsInTransition(0) || !_anim.GetNextAnimatorStateInfo(0).IsTag("BossAttack"));

        public void SetMoving(bool value) => _anim.SetBool(Moving, value);
        public void SetAttack(bool value) => _anim.SetBool(Attacking, value);
        public void SetAttackType(int type) => _anim.SetInteger(AttackType, type);
        public void SetJumpAirborne(bool value) => _anim.SetBool(JumpAirborne, value);
    }
}
