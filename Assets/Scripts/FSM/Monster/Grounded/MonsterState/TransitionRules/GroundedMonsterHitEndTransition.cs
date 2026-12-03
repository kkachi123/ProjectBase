namespace ProjectRE
{
    using System;

    /// <summary>피격 종료 Event 후 현재 대상·공격 간격으로 다음 행동 판정.</summary>
    public class GroundedMonsterHitEndTransition : IEventTransitionRule
    {
        private readonly GetHitEndTransition _end;
        private readonly GroundedMonsterTargetHandler _target;
        private readonly GroundedMonsterAttackHandler _attack;
        public Type NextStateType { get; private set; }

        public GroundedMonsterHitEndTransition(IAnimationEventSource source, GroundedMonsterTargetHandler target, GroundedMonsterAttackHandler attack)
        {
            _end = new GetHitEndTransition(source, typeof(GroundedMonsterReturnState));
            _target = target;
            _attack = attack;
        }

        public void Subscribe() => _end.Subscribe();
        public void Unsubscribe() => _end.Unsubscribe();

        public bool ShouldTransition(float deltaTime)
        {
            if (!_end.ShouldTransition(deltaTime))
                return false;
            NextStateType = !_target.HasValidTarget ? typeof(GroundedMonsterReturnState)
                : _attack.TryPrepareAttack() ? typeof(AttackState) : typeof(GroundedMonsterChaseState);
            return true;
        }
    }
}
