namespace ProjectRE
{
    using System;

    /// <summary>공격 결과 확인 후 다음 공격·추적·복귀 상태 선택.</summary>
    public class GroundedMonsterAttackEndTransition : ITransitionRule
    {
        private readonly GroundedMonsterAttackHandler _attack;
        private readonly GroundedMonsterTargetHandler _target;
        public Type NextStateType { get; private set; }

        public GroundedMonsterAttackEndTransition(GroundedMonsterAttackHandler attack, GroundedMonsterTargetHandler target)
        {
            _attack = attack;
            _target = target;
        }

        public bool ShouldTransition(float deltaTime)
        {
            GroundedMonsterAttackStatus status = _attack.Status;
            if (status == GroundedMonsterAttackStatus.Preparing || status == GroundedMonsterAttackStatus.Attacking)
                return false;

            // 배후 접근 중 상실이면 재인식을 기다린다. 일반 타격 종료 후 상실이면 아래에서 바로 복귀한다.
            if (status == GroundedMonsterAttackStatus.TargetLost && !_target.HasValidTarget)
            {
                NextStateType = typeof(GroundedMonsterLostTargetWaitState);
                return true;
            }

            NextStateType = !_target.HasValidTarget ? typeof(GroundedMonsterReturnState)
                : _attack.TryPrepareAttack() ? typeof(AttackState) : typeof(GroundedMonsterChaseState);
            return true;
        }
    }
}
