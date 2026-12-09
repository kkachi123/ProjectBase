namespace ProjectRE
{
    using System;

    /// <summary>감싼 전이 규칙에 능력 해금 조건을 더한다. 구독·해제는 감싼 규칙에 그대로 전달한다.</summary>
    public sealed class AbilityGatedTransition : IEventTransitionRule
    {
        private readonly ITransitionRule _inner;
        private readonly IAbilityQuery _abilities;
        private readonly AbilityDefinition _ability;

        public AbilityGatedTransition(ITransitionRule inner, IAbilityQuery abilities, AbilityDefinition ability)
        {
            _inner = inner;
            _abilities = abilities;
            _ability = ability;
        }

        public Type NextStateType => _inner.NextStateType;

        // 잠긴 동안에도 감싼 규칙을 평가해 입력 요청을 소비한다. 남은 요청이 해금 직후 실행되지 않게 한다.
        public bool ShouldTransition(float deltaTime)
        {
            bool shouldTransition = _inner.ShouldTransition(deltaTime);
            return shouldTransition && _abilities.IsUnlocked(_ability);
        }

        public void Subscribe()
        {
            if (_inner is IEventTransitionRule eventRule)
                eventRule.Subscribe();
        }

        public void Unsubscribe()
        {
            if (_inner is IEventTransitionRule eventRule)
                eventRule.Unsubscribe();
        }
    }
}
