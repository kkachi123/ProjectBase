namespace ProjectRE
{
    using System;
    using System.Collections.Generic;
    using UnityEngine;

    internal sealed class DemonSlimeStateData : StateFactoryData
    {
        public Transform Owner { get; set; }
        public GroundDetector Ground { get; set; }
        public BossEncounter Encounter { get; set; }
        public BossEngagement Engagement { get; set; }
        public float StaggerHealthPercent { get; set; }
        public float StaggerDuration { get; set; }
        public DemonSlimeAnimator BossAnimator { get; }
        public BossAttackHandler Attack { get; set; }
        public override IAgentMovementStop MovementStop { get; }

        // 사망 시 이동을 멈출 부품과 모션 제어기를 연결한다.
        public DemonSlimeStateData(DemonSlimeAnimator animator, IAgentMovementStop movementStop)
        {
            MovementStop = movementStop;
            BossAnimator = animator;
            Animator = animator;
        }
    }

    /// <summary>데몬 슬라임의 대기·공격 전이를 보스 공용 State에 연결한다.</summary>
    internal sealed class DemonSlimeStateFactory : AgentStateFactory<DemonSlimeStateData>
    {
        /// <summary>공용 피격을 그로기로 교체하고 대기와 공격을 등록한다.</summary>
        protected override void AddAgentStates(DemonSlimeStateData data, Dictionary<Type, AgentStateBase> states)
        {
            states[typeof(HitState)] = new DemonSlimeStaggerState(data);
            states.Add(typeof(DemonSlimeIdleState), new DemonSlimeIdleState());
            states.Add(typeof(AttackState), new BossAttackState(data.BossAnimator, data.Attack,
                () => data.Attack.HasSequence && !data.Health.IsDead.Value && data.Encounter.HasLivingPlayer));
        }

        /// <summary>사망, 그로기, 공격 진행 순으로 전이를 평가한다.</summary>
        protected override void ConfigureTransitions(DemonSlimeStateData data, Dictionary<Type, AgentStateBase> states)
        {
            foreach (var entry in states)
                if (entry.Key != typeof(DeathState))
                    entry.Value.AddTransition(new DeathTransition(data.Health.IsDead));

            var engagement = data.Engagement;
            var stagger = (DemonSlimeStaggerState)states[typeof(HitState)];

            // 준비가 끝난 교전에서 접지한 보스의 현재 체력 비율을 확인한다.
            bool CanStagger() => !stagger.HasStaggered && engagement.IsReady && data.Ground.IsGrounded &&
                data.Health.CurrentHealth.Value <= data.Health.MaxHealth * data.StaggerHealthPercent / 100f;

            var idle = states[typeof(DemonSlimeIdleState)];
            idle.AddTransition(new ConditionTransition(typeof(HitState), CanStagger));
            idle.AddTransition(new ConditionTransition(typeof(AttackState),
                () => engagement.IsReady && TryPrepareAttack(data)));

            var attack = states[typeof(AttackState)];
            attack.AddTransition(new ConditionTransition(typeof(HitState),
                () => data.Attack.IsComplete && CanStagger()));
            attack.AddTransition(new ConditionTransition(typeof(DemonSlimeIdleState),
                () => !data.Attack.HasSequence || data.Attack.IsComplete));

            stagger.AddTransition(new ConditionTransition(typeof(DemonSlimeIdleState),
                () => !engagement.IsReady || stagger.IsFinished));
        }

        /// <summary>접지와 Animator 재진입 조건을 충족하면 수평 거리로 공격을 예약한다.</summary>
        private static bool TryPrepareAttack(DemonSlimeStateData data)
        {
            if (!data.Ground.IsGrounded || !data.BossAnimator.CanStartAttack)
                return false;

            float deltaX = data.Encounter.PlayerPosition.x - data.Owner.position.x;
            float direction = Mathf.Sign(deltaX == 0f ? data.Owner.localScale.x : deltaX);
            return data.Attack.TryPrepareAttack(Mathf.Abs(deltaX), direction, Time.time);
        }
    }
}
