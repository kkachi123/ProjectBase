namespace ProjectRE
{
    using System;
    using System.Collections.Generic;

    /// <summary>지상 Monster 판단·행동 State 및 순서 기반 전이 구성.</summary>
    public class GroundedMonsterStateFactory : AgentStateFactory<GroundedMonsterStateFactoryData>
    {
        protected override void AddAgentStates(GroundedMonsterStateFactoryData data, Dictionary<Type, AgentStateBase> states)
        {
            // 공용 대기 State에 지상 Animator의 정지 자세를 주입한다.
            IGroundedAnimation animator = data.GroundedMonsterAnimator;
            Action enterWaitPose = () =>
            {
                animator.SetMoveSpeed(0f);
                animator.SetGrounded(true);
            };
            Action exitWaitPose = () => animator.SetGrounded(false);

            states.Add(typeof(GroundedMonsterPatrolState), new GroundedMonsterPatrolState(data.Owner, data.MovementHandler,
                data.GroundedMonsterAnimator, data.BehaviorData, data.HomeX));
            states.Add(typeof(GroundedMonsterPatrolWaitState), new GroundedMonsterPatrolWaitState(data.MovementHandler,
                data.BehaviorData, enterWaitPose, exitWaitPose));
            states.Add(typeof(GroundedMonsterChaseState), new GroundedMonsterChaseState(data.MovementHandler, data.GroundedMonsterAnimator, data.Target, data.Attack));
            states.Add(typeof(GroundedMonsterLostTargetWaitState), new GroundedMonsterLostTargetWaitState(data.MovementHandler,
                data.BehaviorData, enterWaitPose, exitWaitPose));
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

            // 재인식을 시간 만료·목적지 도착보다 먼저 등록해 즉시 추적으로 전환한다.
            foreach (Type type in new[] { typeof(GroundedMonsterPatrolState), typeof(GroundedMonsterPatrolWaitState),
                typeof(GroundedMonsterLostTargetWaitState), typeof(GroundedMonsterReturnState) })
                states[type].AddTransition(new ConditionTransition(typeof(GroundedMonsterChaseState), () => data.Target.HasValidTarget));

            var patrol = (GroundedMonsterPatrolState)states[typeof(GroundedMonsterPatrolState)];
            patrol.AddTransition(new ConditionTransition(typeof(GroundedMonsterPatrolWaitState), () => patrol.HasArrived));

            var patrolWait = (GroundedMonsterPatrolWaitState)states[typeof(GroundedMonsterPatrolWaitState)];
            patrolWait.AddTransition(new ConditionTransition(typeof(GroundedMonsterPatrolState), () => patrolWait.HasFinished));

            var lostTargetWait = (GroundedMonsterLostTargetWaitState)states[typeof(GroundedMonsterLostTargetWaitState)];
            lostTargetWait.AddTransition(new ConditionTransition(typeof(GroundedMonsterReturnState), () => lostTargetWait.HasFinished));

            var returning = (GroundedMonsterReturnState)states[typeof(GroundedMonsterReturnState)];
            returning.AddTransition(new ConditionTransition(typeof(GroundedMonsterPatrolState), () => returning.HasArrived));

            var chase = states[typeof(GroundedMonsterChaseState)];
            chase.AddTransition(new ConditionTransition(typeof(GroundedMonsterLostTargetWaitState), () => !data.Target.HasValidTarget));
            chase.AddTransition(new ConditionTransition(typeof(AttackState), data.Attack.TryPrepareAttack));

            var attack = states[typeof(AttackState)];
            attack.AddTransition(new GroundedMonsterAttackEndTransition(data.Attack, data.Target));

            var hit = states[typeof(HitState)];
            hit.AddTransition(new AnimationEndTransition(data.AnimationEventSource, () => ResolveHitEndState(data)));
        }

        /// <summary>피격 모션 종료 시 대상과 공격 가능 여부로 복귀·추적·재공격을 고른다.</summary>
        private static Type ResolveHitEndState(GroundedMonsterStateFactoryData data)
        {
            if (!data.Target.HasValidTarget)
                return typeof(GroundedMonsterReturnState);

            return data.Attack.TryPrepareAttack() ? typeof(AttackState) : typeof(GroundedMonsterChaseState);
        }
    }
}
