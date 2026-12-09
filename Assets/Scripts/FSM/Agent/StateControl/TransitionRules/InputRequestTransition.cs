namespace ProjectRE
{
    using System;

    /// <summary>입력 요청 이벤트를 State 활성 구간에만 구독하고, 요청이 있을 때 파생 클래스의 시작 조건으로 전이를 판정한다.</summary>
    public abstract class InputRequestTransition : IEventTransitionRule
    {
        private readonly bool _keepRequestUntilStart;
        private bool _isSubscribed;
        private bool _requested;

        /// <param name="keepRequestUntilStart">true면 시작 조건이 충족될 때까지 요청을 유지하고, false면 한 번 평가한 뒤 소비한다.</param>
        protected InputRequestTransition(bool keepRequestUntilStart) => _keepRequestUntilStart = keepRequestUntilStart;

        public abstract Type NextStateType { get; }

        public bool ShouldTransition(float deltaTime)
        {
            if (!_requested)
                return false;

            if (!_keepRequestUntilStart)
                _requested = false;
            return CanStart();
        }

        public void Subscribe()
        {
            if (_isSubscribed)
                return;

            AddRequestListener(OnRequested);
            _isSubscribed = true;
        }

        public void Unsubscribe()
        {
            if (_isSubscribed)
            {
                RemoveRequestListener(OnRequested);
                _isSubscribed = false;
            }

            _requested = false;
        }

        protected abstract void AddRequestListener(Action onRequested);
        protected abstract void RemoveRequestListener(Action onRequested);
        protected abstract bool CanStart();

        private void OnRequested() => _requested = true;
    }
}
