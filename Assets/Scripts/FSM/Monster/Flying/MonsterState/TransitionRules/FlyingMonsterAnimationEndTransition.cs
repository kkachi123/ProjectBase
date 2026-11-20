namespace ProjectRE
{
    using System;

    /// <summary>모션 종료 후 대상 상태를 다시 판정.</summary>
    public class FlyingMonsterAnimationEndTransition : IEventTransitionRule
    {
        private readonly GetHitEndTransition _end;
        private readonly FlyingMonsterStateData _data;
        public Type NextStateType { get; private set; }

        public FlyingMonsterAnimationEndTransition(FlyingMonsterStateData data)
        {
            _data = data;
            _end = new GetHitEndTransition(data.AnimationEventSource, typeof(FlyingReturnState));
        }
        public void Subscribe() => _end.Subscribe();
        public void Unsubscribe() => _end.Unsubscribe();
        public bool ShouldTransition(float deltaTime)
        {
            if (!_end.ShouldTransition(deltaTime)) return false;
            NextStateType = _data.Target.HasValidTarget ? typeof(FlyingChaseState)
                : typeof(FlyingReturnState);
            return true;
        }
    }
}
