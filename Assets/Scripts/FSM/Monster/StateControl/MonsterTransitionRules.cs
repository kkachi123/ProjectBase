namespace ProjectRE
{
    using System;
    using System.Collections.Generic;

    internal static class MonsterTransitionRules
    {
        // 먼저 등록한 사망·피격 전이가 행동 전이보다 우선한다. 피격 구독은 State별로 독립적이다.
        internal static void AddDamagePriority(Dictionary<Type, AgentStateBase> states, Health health)
        {
            foreach (var state in states)
            {
                if (state.Key == typeof(DeathState))
                    continue;

                state.Value.AddTransition(new DeathTransition(health.IsDead));
                if (state.Key != typeof(HitState))
                    state.Value.AddTransition(new GetHitTransition(health.CurrentHealth));
            }
        }

        internal static void AddTargetReacquired(Dictionary<Type, AgentStateBase> states,
            IMonsterTarget target, Type chaseState, params Type[] sourceStates)
        {
            foreach (Type state in sourceStates)
                states[state].AddTransition(new ConditionTransition(chaseState, () => target.HasValidTarget));
        }
    }
}
