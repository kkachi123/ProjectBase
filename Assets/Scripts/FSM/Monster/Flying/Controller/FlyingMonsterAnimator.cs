namespace ProjectRE
{
    using UnityEngine;

    /// <summary>비행 몬스터의 공격 모션 값을 전달한다.</summary>
    public class FlyingMonsterAnimator : AgentAnimator, ICombatAnimation
    {
        private int _attacking, _attackType, _attackPhase;

        public override void Initialize()
        {
            base.Initialize();
            var data = (FlyingMonsterAnimationDataSO)_animationData;
            _attacking = Animator.StringToHash(data.IsAttackBool);
            _attackType = Animator.StringToHash(data.AttackTypeInt);
            _attackPhase = Animator.StringToHash(data.AttackPhaseInt);
        }

        public void SetAttack(bool value) => _anim.SetBool(_attacking, value);
        public void SetAttackType(int value) => _anim.SetInteger(_attackType, value);
        public void SetAttackPhase(int value) => _anim.SetInteger(_attackPhase, value);
    }
}
