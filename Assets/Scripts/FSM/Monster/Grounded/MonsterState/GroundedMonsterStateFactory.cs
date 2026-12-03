namespace ProjectRE
{
    using System;
    using System.Collections.Generic;

    /// <summary>지상 Monster 판단·행동 State 및 순서 기반 전이 구성.</summary>
    public class GroundedMonsterStateFactory : AgentStateFactory<GroundedMonsterStateFactoryData>
    {
        protected override void AddAgentStates(GroundedMonsterStateFactoryData data, Dictionary<Type, AgentStateBase> states)
        {
            states.Add(typeof(GroundedMonsterPatrolState), new GroundedMonsterPatrolState(data.Owner, data.MovementHandler,
                data.GroundedMonsterAnimator, data.BehaviorData, data.HomeX));
            states.Add(typeof(GroundedMonsterPatrolWaitState), new GroundedMonsterPatrolWaitState(data.MovementHandler, data.GroundedMonsterAnimator, data.BehaviorData));
            states.Add(typeof(GroundedMonsterChaseState), new GroundedMonsterChaseState(data.MovementHandler, data.GroundedMonsterAnimator, data.Target, data.Attack));
            states.Add(typeof(GroundedMonsterLostTargetWaitState), new GroundedMonsterLostTargetWaitState(data.MovementHandler, data.GroundedMonsterAnimator, data.BehaviorData));
            states.Add(typeof(GroundedMonsterReturnState), new GroundedMonsterReturnState(data.Owner, data.MovementHandler,
                data.GroundedMonsterAnimator, data.HomeX, data.BehaviorData.ArrivalDistance));
            states.Add(typeof(AttackState), new GroundedMonsterAttackState(data.GroundedMonsterAnimator, data.Attack));
            states[typeof(HitState)] = new GroundedMonsterHitState(data.GroundedMonsterAnimator, data.Motor);
        }

        protected override void ConfigureTransitions(GroundedMonsterStateFactoryData data, Dictionary<Type, AgentStateBase> states)
        {
            // State별 독립 구독. 사망·피격을 행동 조건보다 먼저 평가.
            foreach (var pair in states)
            {
                if (pair.Key == typeof(DeathState))
                    continue;
                pair.Value.AddTransition(new DeathTransition(data.Health.IsDead));
                if (pair.Key != typeof(HitState))
                    pair.Value.AddTransition(new GetHitTransition(data.Health.CurrentHealth));
            }

            foreach (Type type in new[] { typeof(GroundedMonsterPatrolState), typeof(GroundedMonsterPatrolWaitState),
                typeof(GroundedMonsterLostTargetWaitState), typeof(GroundedMonsterReturnState) })
                states[type].AddTransition(new GroundedMonsterTargetTransition(data.Target, true, typeof(GroundedMonsterChaseState)));

            states[typeof(GroundedMonsterPatrolState)].AddTransition(new GroundedMonsterPatrolEndTransition((GroundedMonsterPatrolState)states[typeof(GroundedMonsterPatrolState)]));
            states[typeof(GroundedMonsterPatrolWaitState)].AddTransition(new GroundedMonsterPatrolWaitEndTransition((GroundedMonsterPatrolWaitState)states[typeof(GroundedMonsterPatrolWaitState)]));
            states[typeof(GroundedMonsterLostTargetWaitState)].AddTransition(new GroundedMonsterLostTargetWaitEndTransition((GroundedMonsterLostTargetWaitState)states[typeof(GroundedMonsterLostTargetWaitState)]));
            states[typeof(GroundedMonsterReturnState)].AddTransition(new GroundedMonsterReturnEndTransition((GroundedMonsterReturnState)states[typeof(GroundedMonsterReturnState)]));

            states[typeof(GroundedMonsterChaseState)].AddTransition(new GroundedMonsterTargetTransition(data.Target, false, typeof(GroundedMonsterLostTargetWaitState)));
            states[typeof(GroundedMonsterChaseState)].AddTransition(new GroundedMonsterAttackTransition(data.Attack));
            states[typeof(AttackState)].AddTransition(new GroundedMonsterAttackEndTransition(data.Attack, data.Target));
            states[typeof(HitState)].AddTransition(new GroundedMonsterHitEndTransition(data.AnimationEventSource, data.Target, data.Attack));
        }
    }
}
