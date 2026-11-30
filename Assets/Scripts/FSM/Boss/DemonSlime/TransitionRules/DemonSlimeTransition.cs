namespace ProjectRE
{
    using System;

    internal sealed class DemonSlimeTransition<TState> : ITransitionRule where TState : AgentStateBase
    {
        private readonly Func<bool> _condition;
        public Type NextStateType => typeof(TState);

        public DemonSlimeTransition(Func<bool> condition) => _condition = condition;

        public bool ShouldTransition(float deltaTime) => _condition();
    }
}
