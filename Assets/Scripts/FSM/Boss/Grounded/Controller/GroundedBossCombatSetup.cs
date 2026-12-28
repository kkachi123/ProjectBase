namespace ProjectRE
{
    using System;
    using UnityEngine;

    /// <summary>지상 보스의 이동 부품·전략·Factory를 공용 보스 실행에 연결한다.</summary>
    [RequireComponent(typeof(GroundedBossAnimator), typeof(GroundedMotor2D), typeof(GroundDetector))]
    [RequireComponent(typeof(AgentMeleeHitHandler2D), typeof(Collider2D), typeof(BossEncounter))]
    [RequireComponent(typeof(BossAttackHandler), typeof(BossEngagement))]
    public sealed class GroundedBossCombatSetup : BossCombatSetup
    {
        [SerializeField, Tooltip("발사 전 투사체가 지나갈 구간을 표시합니다.")]
        private AttackRangeIndicator2D _projectilePathIndicator;

        [Header("그로기")]
        [SerializeField, Range(0f, 100f), InspectorName("Health Threshold Percent")]
        private float _staggerHealthPercent = 50f;
        [SerializeField, Min(0.1f)] private float _staggerDuration = 1f;

        /// <summary>공용 상태에 지상 공격과 그로기의 진입 조건을 각각 전달한다.</summary>
        internal override BossCombatRuntime Build(Health health, IAnimationEventSource animationEvents)
        {
            var animator = GetComponent<GroundedBossAnimator>();
            var motor = GetComponent<GroundedMotor2D>();
            var ground = GetComponent<GroundDetector>();
            var body = GetComponent<Collider2D>();
            var encounter = GetComponent<BossEncounter>();
            var engagement = GetComponent<BossEngagement>();
            var attack = GetComponent<BossAttackHandler>();

            animator.Initialize();
            encounter.Initialize(body);
            attack.Initialize(animator, new GroundedBossAttackContext(transform, encounter, health, motor, ground, body,
                GetComponent<AgentMeleeHitHandler2D>(), animator.SetJumpAirborne, animator.SetTravelLanding,
                _projectilePathIndicator));

            var states = new BossStateFactory().CreateStates(new BossStateData(animator, motor)
            {
                Owner = transform,
                CombatAnimation = animator,
                CanStartAttack = () => ground.IsGrounded && animator.CanStartAttack,
                CanStagger = () => ground.IsGrounded,
                Encounter = encounter,
                Engagement = engagement,
                StaggerHealthPercent = _staggerHealthPercent,
                StaggerDuration = _staggerDuration,
                Attack = attack,
                Health = health,
                AnimationEventSource = animationEvents
            });

            return new BossCombatRuntime
            {
                States = states,
                InitialState = typeof(BossIdleState),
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
