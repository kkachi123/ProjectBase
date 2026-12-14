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

    /// <summary>데몬 슬라임의 구역 진입·접근·공격 전이를 보스 공용 State에 연결한다.</summary>
    internal sealed class DemonSlimeStateFactory : AgentStateFactory<DemonSlimeStateData>
    {
        /// <summary>보스 State를 등록하고 패턴 취소 직후 남은 공격 실행을 차단한다.</summary>
        protected override void AddAgentStates(DemonSlimeStateData data, Dictionary<Type, AgentStateBase> states)
        {
            states.Add(typeof(DemonSlimeIdleState), new DemonSlimeIdleState());
            states.Add(typeof(DemonSlimeApproachState), new DemonSlimeApproachState(data));
            states.Add(typeof(AttackState), new BossAttackState(data.BossAnimator, data.Attack,
                () => data.Attack.HasSequence && !data.Health.IsDead.Value && data.Encounter.HasLivingPlayer));
        }

        /// <summary>사망을 우선 평가하고 공격 완료 후 전투 구역을 다시 확인한다.</summary>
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
            // 이미 시작한 공격은 상대가 구역 밖으로 이동해도 생존한 대상이 있으면 계속된다.
            attack.AddTransition(new ConditionTransition(typeof(DemonSlimeIdleState), () => !data.Attack.HasSequence));
            attack.AddTransition(new ConditionTransition(typeof(DemonSlimeApproachState), () => data.Attack.IsComplete && encounter.HasPlayerInArena));
            attack.AddTransition(new ConditionTransition(typeof(DemonSlimeIdleState), () => data.Attack.IsComplete));

            var hit = states[typeof(HitState)];
            hit.AddTransition(new AnimationEndTransition(data.AnimationEventSource, typeof(DemonSlimeApproachState)));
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
