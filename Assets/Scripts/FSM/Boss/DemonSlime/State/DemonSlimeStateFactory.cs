namespace ProjectRE
{
    using System;
    using System.Collections.Generic;
    using UnityEngine;

    internal sealed class DemonSlimeStateData : StateFactoryData
    {
        public Transform Owner { get; set; }
        public GroundDetector Ground { get; set; }
        public GroundedMotorData MotorData { get; set; }
        public BossEncounter Encounter { get; set; }
        public DemonSlimeAnimator BossAnimator { get; }
        public GroundedMovementHandler2D Movement { get; set; }
        public BossAttackHandler Attack { get; set; }
        public override IAgentMovementStop MovementStop => Movement;

        public DemonSlimeStateData(DemonSlimeAnimator animator)
        {
            BossAnimator = animator;
            Animator = animator;
        }
    }

    internal sealed class DemonSlimeStateFactory : AgentStateFactory<DemonSlimeStateData>
    {
        protected override void AddAgentStates(DemonSlimeStateData data, Dictionary<Type, AgentStateBase> states)
        {
            states.Add(typeof(DemonSlimeIdleState), new DemonSlimeIdleState());
            states.Add(typeof(DemonSlimeApproachState), new DemonSlimeApproachState(data));
            states.Add(typeof(AttackState), new BossAttackState(data.BossAnimator, data.Attack, () => data.Encounter.HasLivingPlayer));
            states.Add(typeof(BossRecoveryState), new BossRecoveryState(data.Attack, data.BossAnimator.SetRecovery));
        }

        /// <summary>사망을 먼저 평가하고 회복 상태에만 경직 전이 등록.</summary>
        protected override void ConfigureTransitions(DemonSlimeStateData data, Dictionary<Type, AgentStateBase> states)
        {
            foreach (var entry in states)
                if (entry.Key != typeof(DeathState))
                    entry.Value.AddTransition(new DeathTransition(data.Health.IsDead));

            var encounter = data.Encounter;
            var idle = states[typeof(DemonSlimeIdleState)];
            idle.AddTransition(new ConditionTransition(typeof(DemonSlimeApproachState), () => encounter.HasPlayerInArena));

            var approach = states[typeof(DemonSlimeApproachState)];
            approach.AddTransition(new ConditionTransition(typeof(DemonSlimeIdleState), () => !encounter.HasPlayerInArena));
            approach.AddTransition(new ConditionTransition(typeof(AttackState), () => TryPrepareAttack(data)));

            var attack = states[typeof(AttackState)];
            attack.AddTransition(new ConditionTransition(typeof(DemonSlimeIdleState), () => !encounter.HasLivingPlayer));
            attack.AddTransition(new ConditionTransition(typeof(BossRecoveryState), () => data.Attack.IsComplete));

            var recovery = (BossRecoveryState)states[typeof(BossRecoveryState)];
            recovery.AddTransition(new GetHitTransition(data.Health.CurrentHealth));
            recovery.AddTransition(new ConditionTransition(typeof(DemonSlimeIdleState), () => !encounter.HasLivingPlayer));
            recovery.AddTransition(new ConditionTransition(typeof(DemonSlimeApproachState), () => recovery.IsComplete && encounter.HasPlayerInArena));
            recovery.AddTransition(new ConditionTransition(typeof(DemonSlimeIdleState), () => recovery.IsComplete));

            var hit = states[typeof(HitState)];
            hit.AddTransition(new AnimationEndTransition(data.AnimationEventSource, typeof(DemonSlimeApproachState)));
        }

        private static bool TryPrepareAttack(DemonSlimeStateData data)
        {
            if (!data.Ground.IsGrounded)
                return false;

            float deltaX = data.Encounter.PlayerPosition.x - data.Owner.position.x;
            float direction = Mathf.Sign(deltaX == 0f ? data.Owner.localScale.x : deltaX);
            return data.Attack.TryPrepareAttack(Mathf.Abs(deltaX), direction, Time.time);
        }
    }
}
