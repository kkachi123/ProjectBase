namespace ProjectRE
{
    using System;
    using System.Collections.Generic;

    /// <summary>비행 Monster State와 전이 우선순위 구성.</summary>
    public class FlyingMonsterStateFactory : AgentStateFactory<FlyingMonsterStateData>
    {
        protected override void AddAgentStates(FlyingMonsterStateData data, Dictionary<Type, AgentStateBase> states)
        {
            states.Add(typeof(FlyingPatrolWaitState), new FlyingPatrolWaitState(data.MovementHandler, data.Behavior));
            states.Add(typeof(FlyingPatrolState), new FlyingPatrolState(data));
            states.Add(typeof(FlyingChaseState), new FlyingChaseState(data));
            states.Add(typeof(FlyingRetreatState), new FlyingRetreatState(data));
            states.Add(typeof(FlyingLostTargetWaitState), new FlyingLostTargetWaitState(data.MovementHandler, data.Behavior));
            states.Add(typeof(FlyingReturnState), new FlyingReturnState(data));
            states.Add(typeof(AttackState), new FlyingMonsterAttackState(data));
            states[typeof(HitState)] = new FlyingMonsterHitState(data.FlyingAnimator, data.MovementHandler);
        }

        protected override void ConfigureTransitions(FlyingMonsterStateData data, Dictionary<Type, AgentStateBase> states)
        {
            // State마다 피격 이벤트를 따로 구독하고, 사망·피격을 일반 행동보다 먼저 평가한다.
            foreach (var pair in states)
            {
                if (pair.Key == typeof(DeathState)) continue;
                pair.Value.AddTransition(new DeathTransition(data.Health.IsDead));
                if (pair.Key != typeof(HitState))
                    pair.Value.AddTransition(new GetHitTransition(data.Health.CurrentHealth));
            }

            // 재인식은 대기 만료나 복귀 완료보다 우선한다.
            foreach (Type type in new[] { typeof(FlyingPatrolWaitState), typeof(FlyingPatrolState),
                typeof(FlyingLostTargetWaitState), typeof(FlyingReturnState) })
                states[type].AddTransition(new ConditionTransition(typeof(FlyingChaseState), () => data.Target.HasValidTarget));

            var patrol = (FlyingPatrolState)states[typeof(FlyingPatrolState)];
            patrol.AddTransition(new ConditionTransition(typeof(FlyingPatrolWaitState), () => patrol.Arrived));

            var patrolWait = (FlyingPatrolWaitState)states[typeof(FlyingPatrolWaitState)];
            patrolWait.AddTransition(new ConditionTransition(typeof(FlyingPatrolState), () => patrolWait.HasFinished));

            var lostTargetWait = (FlyingLostTargetWaitState)states[typeof(FlyingLostTargetWaitState)];
            lostTargetWait.AddTransition(new ConditionTransition(typeof(FlyingReturnState), () => lostTargetWait.HasFinished));

            var returning = (FlyingReturnState)states[typeof(FlyingReturnState)];
            returning.AddTransition(new ConditionTransition(typeof(FlyingPatrolState), () => returning.Arrived));

            var chase = states[typeof(FlyingChaseState)];
            chase.AddTransition(new ConditionTransition(typeof(FlyingLostTargetWaitState), () => !data.Target.HasValidTarget));
            chase.AddTransition(new ConditionTransition(typeof(AttackState), data.Attack.TryPrepareAttack));

            var retreat = (FlyingRetreatState)states[typeof(FlyingRetreatState)];
            retreat.AddTransition(new ConditionTransition(typeof(FlyingLostTargetWaitState), () => !data.Target.HasValidTarget));
            retreat.AddTransition(new ConditionTransition(typeof(FlyingChaseState), () => retreat.Finished));

            var attack = states[typeof(AttackState)];
            attack.AddTransition(new FlyingMonsterAttackEndTransition(data));

            var hit = states[typeof(HitState)];
            hit.AddTransition(new AnimationEndTransition(data.AnimationEventSource,
                () => data.Target.HasValidTarget ? typeof(FlyingChaseState) : typeof(FlyingReturnState)));
        }
    }
}
