namespace ProjectRE
{
    using System;

    /// <summary>State 종료 전이가 구체 Controller 대신 구독하는 모션 종료 이벤트 계약.</summary>
    public interface IAnimationEventSource
    {
        event Action OnAnimationEnded;
    }

    /// <summary>현재 State에서 받은 모션 종료 신호를 전이 평가 시 한 번 소비한다.</summary>
    /// <remarks>목적 State는 고정 타입이나 평가 시점의 접지·대상 상태에 따라 결정할 수 있다.</remarks>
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

            // 피격 등으로 먼저 전이한 경우 보류된 신호가 다음 진입에 남지 않게 한다.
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
