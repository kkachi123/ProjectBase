namespace ProjectRE
{
    using System;

    /// <summary>Factory가 전달한 조건을 평가하고 등록된 목적 State로 연결한다.</summary>
    internal sealed class ConditionTransition : ITransitionRule
    {
        private readonly Func<bool> _condition;
        public Type NextStateType { get; }

        public ConditionTransition(Type nextStateType, Func<bool> condition)
        {
            NextStateType = nextStateType;
            _condition = condition;
        }

        public bool ShouldTransition(float deltaTime) => _condition();
    }
}
