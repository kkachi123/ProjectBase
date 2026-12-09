namespace ProjectRE
{
    using System;

    public interface ITransitionRule
    {
        Type NextStateType { get; }
        bool ShouldTransition(float deltaTime);
    }

    public interface IEventTransitionRule : ITransitionRule
    {
        void Subscribe();
        void Unsubscribe();
    }
}
