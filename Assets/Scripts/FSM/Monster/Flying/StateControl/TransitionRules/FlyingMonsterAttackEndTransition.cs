namespace ProjectRE
{
    using System;

    /// <summary>공격이 끝난 뒤 대상 유효성과 장착 공격의 후퇴 설정으로 다음 State를 고른다.</summary>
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
                // 상실 대기로 가면 후퇴 Exit를 거치지 않으므로 여기서 지연된 간격을 시작한다.
                if (_data.Attack.RetreatAfterAttack) _data.Attack.StartCooldown();
                NextStateType = typeof(FlyingLostTargetWaitState);
            }
            else
                NextStateType = _data.Attack.RetreatAfterAttack ? typeof(FlyingRetreatState) : typeof(FlyingChaseState);
            return true;
        }
    }
}
