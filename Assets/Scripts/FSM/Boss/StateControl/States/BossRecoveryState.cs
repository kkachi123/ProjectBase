namespace ProjectRE
{
    using System;
    using UnityEngine;

    internal interface IBossRecoveryAction
    {
        bool IsComplete { get; }
        void Begin(BossAttackSO completedAttack);
        void Tick(float now);
        void End();
    }

    /// <summary>완료된 공격의 회복 모션과 지속 시간을 적용한다. 경직과 다음 전이는 Factory가 구성한다.</summary>
    internal sealed class BossRecoveryState : AgentStateBase
    {
        private readonly BossAttackHandler _attack;
        private readonly Action<int> _setRecoveryAnimation;
        private readonly IBossRecoveryAction _recoveryAction;
        private float _endsAt;

        public bool IsComplete => Time.time >= _endsAt && (_recoveryAction?.IsComplete ?? true);

        public BossRecoveryState(BossAttackHandler attack, Action<int> setRecoveryAnimation,
            IBossRecoveryAction recoveryAction = null)
        {
            _attack = attack;
            _setRecoveryAnimation = setRecoveryAnimation;
            _recoveryAction = recoveryAction;
        }

        protected override void OnEnter()
        {
            float now = Time.time;
            var (attackType, duration, completedAttack) = _attack.BeginRecovery(now);
            _setRecoveryAnimation(attackType);
            _endsAt = now + duration;
            _recoveryAction?.Begin(completedAttack);
        }

        protected override void OnExecute(float deltaTime) => _recoveryAction?.Tick(Time.time);

        protected override void OnExit()
        {
            _recoveryAction?.End();
            _setRecoveryAnimation(0);
        }
    }
}
