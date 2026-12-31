namespace ProjectRE
{
    using System;
    using UniRx;
    /// <summary>현재 사망 값에 따른 DeathState 전이 판정.</summary>
    public class DeathTransition : ITransitionRule
    {
        public Type NextStateType => typeof(DeathState);
        private readonly IReadOnlyReactiveProperty<bool> _isDead;

        public DeathTransition(IReadOnlyReactiveProperty<bool> isDead)
        {
            _isDead = isDead;
        }

        public bool ShouldTransition(float deltaTime)
        {
            return _isDead.Value;
        }
    }
}
