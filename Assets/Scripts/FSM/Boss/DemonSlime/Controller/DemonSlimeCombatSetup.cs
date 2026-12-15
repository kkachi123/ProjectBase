namespace ProjectRE
{
    using System;
    using UnityEngine;

    /// <summary>데몬 슬라임의 지상 부품·전략·Factory를 공용 보스 실행에 연결한다.</summary>
    [RequireComponent(typeof(DemonSlimeAnimator), typeof(GroundedMotor2D), typeof(GroundDetector))]
    [RequireComponent(typeof(AgentMeleeHitHandler2D), typeof(Collider2D), typeof(BossEncounter))]
    [RequireComponent(typeof(BossAttackHandler), typeof(BossEngagement))]
    public sealed class DemonSlimeCombatSetup : BossCombatSetup
    {
        [SerializeField, Tooltip("검기 발사 전 실제 투사체가 지나갈 구간을 표시합니다.")]
        private AttackRangeIndicator2D _projectilePathIndicator;

        /// <summary>지상 모터를 공격과 이동 정지에 연결하고 교전 상태를 조립한다.</summary>
        internal override BossCombatRuntime Build(Health health, IAnimationEventSource animationEvents)
        {
            var animator = GetComponent<DemonSlimeAnimator>();
            var motor = GetComponent<GroundedMotor2D>();
            var ground = GetComponent<GroundDetector>();
            var body = GetComponent<Collider2D>();
            var encounter = GetComponent<BossEncounter>();
            var engagement = GetComponent<BossEngagement>();
            var attack = GetComponent<BossAttackHandler>();

            animator.Initialize();
            encounter.Initialize(body);
            attack.Initialize(animator, new GroundedBossAttackContext(transform, encounter, health, motor, ground, body,
                GetComponent<AgentMeleeHitHandler2D>(), animator.SetJumpAirborne, _projectilePathIndicator));

            var states = new DemonSlimeStateFactory().CreateStates(new DemonSlimeStateData(animator, motor)
            {
                Owner = transform,
                Ground = ground,
                Encounter = encounter,
                Engagement = engagement,
                Attack = attack,
                Health = health,
                AnimationEventSource = animationEvents
            });

            return new BossCombatRuntime
            {
                States = states,
                InitialState = typeof(DemonSlimeIdleState),
                Encounter = encounter,
                Engagement = engagement,
                DeathAnimation = animator,
                MovementStop = motor,
                Attack = attack,
                RefreshSensors = ground.UpdateGroundedStatus
            };
        }
    }
}
