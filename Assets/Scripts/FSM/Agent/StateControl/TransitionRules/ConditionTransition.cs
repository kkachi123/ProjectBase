namespace ProjectRE
{
    using System;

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
