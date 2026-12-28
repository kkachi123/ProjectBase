namespace ProjectRE
{
    using System;

    /// <summary>공격 종료 확인. 배후 접근 중 상실은 재인식 대기, 그 밖은 전달받은 규칙으로 다음 상태 선택.</summary>
    public class GroundedMonsterAttackEndTransition : ITransitionRule
    {
        private readonly GroundedMonsterAttackHandler _attack;
        private readonly GroundedMonsterTargetHandler _target;
        private readonly Func<Type> _resolveNextState;
        public Type NextStateType { get; private set; }

        public GroundedMonsterAttackEndTransition(GroundedMonsterAttackHandler attack, GroundedMonsterTargetHandler target,
            Func<Type> resolveNextState)
        {
            _attack = attack;
            _target = target;
            _resolveNextState = resolveNextState;
        }

        public bool ShouldTransition(float deltaTime)
        {
            GroundedMonsterAttackStatus status = _attack.Status;
            if (status == GroundedMonsterAttackStatus.Preparing || status == GroundedMonsterAttackStatus.Attacking)
                return false;

            // 배후 접근 중 상실이면 재인식을 기다린다. 그 밖의 종료는 공통 규칙이 상실 시 바로 복귀시킨다.
            if (status == GroundedMonsterAttackStatus.TargetLost && !_target.HasValidTarget)
            {
                NextStateType = typeof(GroundedMonsterLostTargetWaitState);
                return true;
            }

            NextStateType = _resolveNextState();
            return true;
        }
    }
}
