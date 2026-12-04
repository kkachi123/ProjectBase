namespace ProjectRE
{
    using System;
    using UnityEngine;

    internal sealed class BossRecoveryState : AgentStateBase
    {
        private readonly BossAttackHandler _attack;
        private readonly Action<int> _setRecoveryAnimation;
        private float _endsAt;

        public bool IsComplete => Time.time >= _endsAt;

        public BossRecoveryState(BossAttackHandler attack, Action<int> setRecoveryAnimation)
        {
            _attack = attack;
            _setRecoveryAnimation = setRecoveryAnimation;
        }

        protected override void OnEnter()
        {
            float now = Time.time;
            var (attackType, duration) = _attack.BeginRecovery(now);
            _setRecoveryAnimation(attackType);
            _endsAt = now + duration;
        }

        protected override void OnExecute(float deltaTime) { }
        protected override void OnExit() => _setRecoveryAnimation(0);
    }
}
