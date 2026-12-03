namespace ProjectRE
{
    using System;

    public interface IAnimationEventSource
    {
        event Action OnAnimationEnded;
    }

    /// <summary>애니메이션 종료 신호를 소비하고 다음 상태를 결정.</summary>
    public sealed class AnimationEndTransition : IEventTransitionRule
    {
        private readonly IAnimationEventSource _eventSource;
        private readonly Func<Type> _resolveNextState;
        private bool _isSubscribed;
        private bool _animationEnded;

        public Type NextStateType { get; private set; }

        public AnimationEndTransition(IAnimationEventSource eventSource, Type nextStateType)
            : this(eventSource, () => nextStateType)
        {
        }

        public AnimationEndTransition(IAnimationEventSource eventSource, Func<Type> resolveNextState)
        {
            _eventSource = eventSource;
            _resolveNextState = resolveNextState;
        }

        public void Subscribe()
        {
            if (_isSubscribed)
                return;

            _eventSource.OnAnimationEnded += MarkAnimationEnded;
            _isSubscribed = true;
        }

        public void Unsubscribe()
        {
            if (_isSubscribed)
            {
                _eventSource.OnAnimationEnded -= MarkAnimationEnded;
                _isSubscribed = false;
            }

            _animationEnded = false;
        }

        public bool ShouldTransition(float deltaTime)
        {
            if (!_animationEnded)
                return false;

            _animationEnded = false;
            NextStateType = _resolveNextState();
            return true;
        }

        private void MarkAnimationEnded()
        {
            _animationEnded = true;
        }
    }
}
