namespace ProjectRE
{
    using System;
    using UnityEngine;

    /// <summary>완료된 공격의 회복 모션과 지속 시간을 적용한다. 경직과 다음 전이는 Factory가 구성한다.</summary>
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
