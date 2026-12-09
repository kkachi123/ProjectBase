namespace ProjectRE
{
    using System;
    using System.Collections.Generic;

    public abstract class AgentStateBase
    {
        private readonly List<ITransitionRule> _transitionRules = new();
        public event Action<Type> OnTransition;

        public void Enter()
        {
            foreach (ITransitionRule rule in _transitionRules)
            {
                if (rule is IEventTransitionRule eventRule)
                    eventRule.Subscribe();
            }

            OnEnter();
        }

        protected abstract void OnEnter();

        /// <summary>등록 순서로 전이를 평가하며, 전이 프레임에는 이전 상태의 동작을 실행하지 않는다.</summary>
        public void Execute(float deltaTime)
        {
            if (ShouldTransition(deltaTime))
                return;

            OnExecute(deltaTime);
        }

        protected abstract void OnExecute(float deltaTime);

        public void Exit()
        {
            foreach (ITransitionRule rule in _transitionRules)
            {
                if (rule is IEventTransitionRule eventRule)
                    eventRule.Unsubscribe();
            }
            OnExit();
        }

        protected virtual void OnExit() { }

        private bool ShouldTransition(float deltaTime)
        {
            foreach (ITransitionRule rule in _transitionRules)
            {
                if (!rule.ShouldTransition(deltaTime))
                    continue;

                OnTransition?.Invoke(rule.NextStateType);
                return true;
            }

            return false;
        }

        public void AddTransition(ITransitionRule rule)
        {
            _transitionRules.Add(rule);
        }
    }
}
