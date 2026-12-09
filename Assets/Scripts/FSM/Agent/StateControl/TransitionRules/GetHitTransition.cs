namespace ProjectRE
{
    using System;
    using UniRx;
    public class GetHitTransition : IEventTransitionRule
    {
        public Type NextStateType => typeof(HitState);
        private readonly IReadOnlyReactiveProperty<float> _currentHealth;
        private IDisposable _subscription;
        private bool _shouldTransition;

        public GetHitTransition(IReadOnlyReactiveProperty<float> currentHealth)
        {
            _currentHealth = currentHealth;
        }

        public void Subscribe()
        {
            if (_subscription != null)
                return;

            _subscription = _currentHealth
                .Pairwise()
                .Where(pair => pair.Current < pair.Previous)
                .Subscribe(_ => TriggerTransition());
        }

        public void Unsubscribe()
        {
            _subscription?.Dispose();
            _subscription = null;
            _shouldTransition = false;
        }

        private void TriggerTransition()
        {
            _shouldTransition = true;
        }

        public bool ShouldTransition(float deltaTime)
        {
            return _shouldTransition;
        }
    }
}
