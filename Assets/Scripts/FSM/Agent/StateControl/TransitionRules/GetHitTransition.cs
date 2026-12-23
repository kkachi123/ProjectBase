namespace ProjectRE
{
    using System;

    /// <summary>State가 활성인 동안 받은 피해로 피격 State 전이를 판정한다.</summary>
    public class GetHitTransition : IEventTransitionRule
    {
        public Type NextStateType => typeof(HitState);
        private readonly Health _health;
        private bool _shouldTransition;

        public GetHitTransition(Health health)
        {
            _health = health;
        }

        public void Subscribe()
        {
            _health.Damaged += TriggerTransition;
        }

        public void Unsubscribe()
        {
            _health.Damaged -= TriggerTransition;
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
