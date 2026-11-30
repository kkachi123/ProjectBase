namespace ProjectRE
{
    using System;
    using System.Collections.Generic;

    internal sealed class DemonSlimeStateData : StateFactoryData
    {
        public DemonSlimeController Boss { get; set; }
        public DemonSlimeAnimator BossAnimator { get; }
        public GroundedMovementHandler2D Movement { get; set; }
        public DemonSlimeAttackHandler Attack { get; set; }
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
            states.Add(typeof(AttackState), new DemonSlimeAttackState(data));
            states.Add(typeof(DemonSlimeRecoveryState), new DemonSlimeRecoveryState(data));
        }

        /// <summary>사망을 먼저 평가하고 회복 상태에만 경직 전이 등록.</summary>
        protected override void ConfigureTransitions(DemonSlimeStateData data, Dictionary<Type, AgentStateBase> states)
        {
            foreach (var entry in states)
                if (entry.Key != typeof(DeathState))
                    entry.Value.AddTransition(new DeathTransition(data.Health.IsDead));

            var boss = data.Boss;
            var idle = states[typeof(DemonSlimeIdleState)];
            idle.AddTransition(new DemonSlimeTransition<DemonSlimeApproachState>(() => boss.HasPlayerInArena));

            var approach = states[typeof(DemonSlimeApproachState)];
            approach.AddTransition(new DemonSlimeTransition<DemonSlimeIdleState>(() => !boss.HasPlayerInArena));
            approach.AddTransition(new DemonSlimeTransition<AttackState>(boss.TryPrepareAttack));

            var attack = states[typeof(AttackState)];
            attack.AddTransition(new DemonSlimeTransition<DemonSlimeIdleState>(() => !boss.HasLivingPlayer));
            attack.AddTransition(new DemonSlimeTransition<DemonSlimeRecoveryState>(() => data.Attack.IsComplete));

            var recovery = (DemonSlimeRecoveryState)states[typeof(DemonSlimeRecoveryState)];
            recovery.AddTransition(new DemonSlimeTransition<HitState>(() => recovery.StaggerRequested));
            recovery.AddTransition(new DemonSlimeTransition<DemonSlimeIdleState>(() => !boss.HasLivingPlayer));
            recovery.AddTransition(new DemonSlimeTransition<DemonSlimeApproachState>(() => recovery.IsComplete && boss.HasPlayerInArena));
            recovery.AddTransition(new DemonSlimeTransition<DemonSlimeIdleState>(() => recovery.IsComplete));

            states[typeof(HitState)].AddTransition(new GetHitEndTransition(data.AnimationEventSource, typeof(DemonSlimeApproachState)));
        }
    }
}
