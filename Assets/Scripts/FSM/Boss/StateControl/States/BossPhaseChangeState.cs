namespace ProjectRE
{
    using UnityEngine;

    /// <summary>일어나 모습이 바뀌는 동안 공격과 피해를 막고 2페이즈로 넘긴다.</summary>
    internal sealed class BossPhaseChangeState : AgentStateBase
    {
        private readonly BossStateData _data;

        internal BossPhaseChangeState(BossStateData data) => _data = data;

        protected override void OnEnter()
        {
            _data.Attack.CurrentPhase = BossPhase.Second;
            _data.Health.IsInvulnerable = true;
        }

        protected override void OnExecute(float deltaTime) { }

        protected override void OnExit()
        {
            _data.Health.IsInvulnerable = false;
            _data.Attack.StartRecovery(Time.time);
        }
    }
}
