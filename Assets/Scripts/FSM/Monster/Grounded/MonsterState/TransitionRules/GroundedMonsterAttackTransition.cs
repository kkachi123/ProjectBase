namespace ProjectRE
{
    using System;

    /// <summary>입력 요청 없이 거리·공격 간격으로 다음 공격 준비.</summary>
    public class GroundedMonsterAttackTransition : ITransitionRule
    {
        private readonly GroundedMonsterAttackHandler _attack;
        public Type NextStateType => typeof(AttackState);
        public GroundedMonsterAttackTransition(GroundedMonsterAttackHandler attack) => _attack = attack;
        public bool ShouldTransition(float deltaTime) => _attack.TryPrepareAttack();
    }
}
