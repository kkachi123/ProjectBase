namespace ProjectRE
{
    using UnityEngine;

    public sealed class DemonSlimeAnimator : AgentAnimator, ICombatAnimation
    {
        private static readonly int Moving = Animator.StringToHash("IsMoving");
        private static readonly int Attacking = Animator.StringToHash("IsAttack");
        private static readonly int AttackType = Animator.StringToHash("AttackType");
        private static readonly int JumpAirborne = Animator.StringToHash("IsJumpAirborne");
        private static readonly int RecoveryType = Animator.StringToHash("RecoveryType");

        public void SetMoving(bool value) => _anim.SetBool(Moving, value);
        public void SetAttack(bool value) => _anim.SetBool(Attacking, value);
        public void SetAttackType(int type) => _anim.SetInteger(AttackType, type);
        public void SetJumpAirborne(bool value) => _anim.SetBool(JumpAirborne, value);
        public void SetRecovery(int type) => _anim.SetInteger(RecoveryType, type);
    }
}
