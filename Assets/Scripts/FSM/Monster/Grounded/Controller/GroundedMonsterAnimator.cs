namespace ProjectRE
{
    using UnityEngine;

    /// <summary>지상 몬스터의 이동과 공격 모션 값을 전달한다.</summary>
    public class GroundedMonsterAnimator : AgentAnimator, IGroundedAnimation, ICombatAnimation
    {
        private int _grounded, _moveSpeed, _attacking, _attackType, _attackPhase;

        public override void Initialize()
        {
            base.Initialize();
            var data = (GroundedMonsterAnimationDataSO)_animationData;
            _grounded = Animator.StringToHash(data.IsGroundedBool);
            _moveSpeed = Animator.StringToHash(data.MoveSpeedFloat);
            _attacking = Animator.StringToHash(data.IsAttackBool);
            _attackType = Animator.StringToHash(data.AttackTypeInt);
            _attackPhase = Animator.StringToHash(data.AttackPhaseInt);
        }

        public void SetGrounded(bool value) => _anim.SetBool(_grounded, value);
        public void SetMoveSpeed(float value) => _anim.SetFloat(_moveSpeed, value);
        public void SetAttack(bool value) => _anim.SetBool(_attacking, value);
        public void SetAttackType(int value) => _anim.SetInteger(_attackType, value);
        public void SetAttackPhase(int value) => _anim.SetInteger(_attackPhase, value);
    }
}
