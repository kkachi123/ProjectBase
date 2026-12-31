namespace ProjectRE
{
    using System;
    using System.Collections.Generic;
    using UnityEngine;

    internal sealed class BossStateData : StateFactoryData
    {
        public Transform Owner { get; set; }
        public Func<bool> CanStartAttack { get; set; }
        /// <summary>바닥에 있는지 확인한다. 공중에서 시작한 그로기는 바닥에 닿은 때부터 시간을 잰다.</summary>
        public Func<bool> IsOnFloor { get; set; }
        public BossEncounter Encounter { get; set; }
        public BossEngagement Engagement { get; set; }
        public float StaggerHealthPercent { get; set; }
        public float StaggerDuration { get; set; }
        public bool ChangesPhase { get; set; }
        public ICombatAnimation CombatAnimation { get; set; }
        public BossAttackHandler Attack { get; set; }
        /// <summary>패턴 사이에 걷는 상태. 걷지 않는 보스는 비워 둔다.</summary>
        public BossApproachState Approach { get; set; }
        public override IAgentMovementStop MovementStop { get; }

        // 사망 시 이동을 멈출 부품과 모션 제어기를 연결한다.
        public BossStateData(AgentAnimator animator, IAgentMovementStop movementStop)
        {
            MovementStop = movementStop;

            Animator = animator;
        }
    }

    /// <summary>보스별 진입 조건으로 공용 전이를 구성한다.</summary>
    internal sealed class BossStateFactory : AgentStateFactory<BossStateData>
    {
        /// <summary>보스 그로기·대기·공격과, 보스에 따라 전환과 걷기를 등록한다.</summary>
        protected override void AddAgentStates(BossStateData data, Dictionary<Type, AgentStateBase> states)
        {
            states[typeof(HitState)] = new BossStaggerState(data);
            states.Add(typeof(BossIdleState), new BossIdleState());
            states.Add(typeof(AttackState), new BossAttackState(data.CombatAnimation, data.Attack,
                () => data.Attack.HasSequence && !data.Health.IsDead.Value && data.Encounter.HasLivingPlayer));
            if (data.ChangesPhase)
                states.Add(typeof(BossPhaseChangeState), new BossPhaseChangeState(data));
            if (data.Approach != null)
                states.Add(typeof(BossApproachState), data.Approach);
        }

        /// <summary>사망, 그로기, 공격 진행 순으로 전이를 평가한다.</summary>
        protected override void ConfigureTransitions(BossStateData data, Dictionary<Type, AgentStateBase> states)
        {
            foreach (var entry in states)
                if (entry.Key != typeof(DeathState))
                    entry.Value.AddTransition(new DeathTransition(data.Health.IsDead));

            var engagement = data.Engagement;
            var stagger = (BossStaggerState)states[typeof(HitState)];

            // 준비가 끝난 교전에서 현재 체력 비율만 확인해, 공격 중이거나 공중에 있어도 바로 끊는다.
            bool CanStagger() => !stagger.HasStaggered && engagement.IsReady &&
                data.Health.CurrentHealth.Value <= data.Health.MaxHealth * data.StaggerHealthPercent / 100f;

            var idle = states[typeof(BossIdleState)];
            idle.AddTransition(new ConditionTransition(typeof(HitState), CanStagger));
            idle.AddTransition(new ConditionTransition(typeof(AttackState),
                () => engagement.IsReady && TryPrepareAttack(data)));

            var attack = states[typeof(AttackState)];
            attack.AddTransition(new ConditionTransition(typeof(HitState), CanStagger));
            attack.AddTransition(new ConditionTransition(typeof(BossIdleState),
                () => !data.Attack.HasSequence || data.Attack.IsComplete));

            // 페이즈가 있는 보스는 그로기에서 일어나며 바로 전환으로 잇는다.
            stagger.AddTransition(new ConditionTransition(
                data.ChangesPhase ? typeof(BossPhaseChangeState) : typeof(BossIdleState),
                () => !engagement.IsReady || stagger.IsFinished));
            if (data.ChangesPhase)
                states[typeof(BossPhaseChangeState)].AddTransition(
                    new ConditionTransition(typeof(BossIdleState), data.CanStartAttack));

            if (data.Approach == null)
                return;

            // 공격을 시작할 수 없는 동안만 걷고, 공격은 대기로 돌아온 뒤 시작한다.
            idle.AddTransition(new ConditionTransition(typeof(BossApproachState),
                () => engagement.IsReady && data.CanStartAttack() && data.Approach.ShouldStart && !CanPrepareAttack(data)));
            data.Approach.AddTransition(new ConditionTransition(typeof(HitState), CanStagger));
            data.Approach.AddTransition(new ConditionTransition(typeof(BossIdleState),
                () => !engagement.IsReady || data.Approach.HasArrived || CanPrepareAttack(data)));
        }

        private static bool CanPrepareAttack(BossStateData data) => data.Attack.CanPrepareAttack(
            Mathf.Abs(data.Encounter.PlayerPosition.x - data.Owner.position.x), Time.time);

        /// <summary>보스별 공격 시작 조건을 충족하면 수평 거리로 공격을 예약한다.</summary>
        private static bool TryPrepareAttack(BossStateData data)
        {
            if (!data.CanStartAttack())
                return false;

            float deltaX = data.Encounter.PlayerPosition.x - data.Owner.position.x;
            float direction = Mathf.Sign(deltaX == 0f ? data.Owner.localScale.x : deltaX);
            return data.Attack.TryPrepareAttack(Mathf.Abs(deltaX), direction, Time.time);
        }
    }
}
