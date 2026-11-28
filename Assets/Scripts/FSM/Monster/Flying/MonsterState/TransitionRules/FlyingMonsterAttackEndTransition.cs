namespace ProjectRE
{
    using System;

    /// <summary>공격 종료 후 대상 상태에 따른 전이.</summary>
    public class FlyingMonsterAttackEndTransition : ITransitionRule
    {
        private readonly FlyingMonsterStateData _data;
        public Type NextStateType { get; private set; }
        public FlyingMonsterAttackEndTransition(FlyingMonsterStateData data) => _data = data;
        public bool ShouldTransition(float deltaTime)
        {
            if (!_data.Attack.Completed) return false;
            if (!_data.Target.HasValidTarget)
            {
                if (_data.Attack.RetreatAfterAttack) _data.Attack.StartCooldown();
                NextStateType = typeof(FlyingLostTargetWaitState);
            }
            else
                NextStateType = _data.Attack.RetreatAfterAttack ? typeof(FlyingRetreatState) : typeof(FlyingChaseState);
            return true;
        }
    }
}
