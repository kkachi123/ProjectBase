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
        /// <summary>대기와 공격 State를 등록하고 패턴 취소 직후 남은 공격 실행을 차단한다.</summary>
        protected override void AddAgentStates(DemonSlimeStateData data, Dictionary<Type, AgentStateBase> states)
        {
            states.Add(typeof(DemonSlimeIdleState), new DemonSlimeIdleState());
            states.Add(typeof(AttackState), new BossAttackState(data.BossAnimator, data.Attack,
                () => data.Attack.HasSequence && !data.Health.IsDead.Value && data.Encounter.HasLivingPlayer));
        }

        /// <summary>사망을 우선 평가하고 대기 중 준비된 공격만 시작한다.</summary>
        protected override void ConfigureTransitions(DemonSlimeStateData data, Dictionary<Type, AgentStateBase> states)
        {
            foreach (var entry in states)
                if (entry.Key != typeof(DeathState))
                    entry.Value.AddTransition(new DeathTransition(data.Health.IsDead));

            var engagement = data.Engagement;
            var idle = states[typeof(DemonSlimeIdleState)];
            idle.AddTransition(new ConditionTransition(typeof(AttackState),
                () => engagement.IsReady && TryPrepareAttack(data)));

            var attack = states[typeof(AttackState)];
            attack.AddTransition(new ConditionTransition(typeof(DemonSlimeIdleState),
                () => !data.Attack.HasSequence || data.Attack.IsComplete));

            var hit = states[typeof(HitState)];
            hit.AddTransition(new AnimationEndTransition(data.AnimationEventSource, typeof(DemonSlimeIdleState)));
        }

        /// <summary>접지와 Animator 재진입 조건을 충족하면 수평 거리로 공격을 예약한다.</summary>
        private static bool TryPrepareAttack(DemonSlimeStateData data)
        {
            if (!data.Ground.IsGrounded || !data.BossAnimator.IsOutsideAttackGroup)
                return false;

            float deltaX = data.Encounter.PlayerPosition.x - data.Owner.position.x;
            float direction = Mathf.Sign(deltaX == 0f ? data.Owner.localScale.x : deltaX);
            return data.Attack.TryPrepareAttack(Mathf.Abs(deltaX), direction, Time.time);
        }
    }
}
