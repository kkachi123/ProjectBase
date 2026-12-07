namespace ProjectRE
{
    using System;
    using UnityEngine;

    /// <summary>데몬 슬라임의 지상 부품·전략·Factory를 공용 보스 실행에 연결한다.</summary>
    [RequireComponent(typeof(DemonSlimeAnimator), typeof(GroundedMotor2D), typeof(GroundDetector))]
    [RequireComponent(typeof(AgentMeleeHitHandler2D), typeof(Collider2D), typeof(BossEncounter))]
    [RequireComponent(typeof(BossAttackHandler))]
    public sealed class DemonSlimeCombatSetup : BossCombatSetup
    {
        private const int StaggerEndCue = 3;
        private const int DeathEndCue = 4;

        [Header("이동")]
        [SerializeField, Tooltip("플레이어에게 걸어서 접근할 때 사용하는 이동 설정입니다.")]
        private GroundedMotorData _motorData;

        [SerializeField, Tooltip("공격 준비 중 실제 타격 범위와 타격까지의 진행을 표시합니다.")]
        private AttackRangeIndicator2D _attackRangeIndicator;
        [SerializeField, Tooltip("검기 발사 전 실제 투사체가 지나갈 구간을 표시합니다.")]
        private AttackRangeIndicator2D _projectilePathIndicator;

        // Animation Clip의 종료 Cue 번호를 Controller가 검사할 State 타입으로 변환한다.
        internal override Type ResolveEndCue(int cue) => cue switch
        {
            StaggerEndCue => typeof(HitState),
            DeathEndCue => typeof(DeathState),
            _ => null
        };

        internal override BossCombatRuntime Build(Health health, IAnimationEventSource animationEvents)
        {
            var animator = GetComponent<DemonSlimeAnimator>();
            var motor = GetComponent<GroundedMotor2D>();
            var ground = GetComponent<GroundDetector>();
            var body = GetComponent<Collider2D>();
            var encounter = GetComponent<BossEncounter>();
            var attack = GetComponent<BossAttackHandler>();
            var shoulderVolley = GetComponent<DemonSlimeShoulderVolley>();
            var movement = new GroundedMovementHandler2D(motor, _motorData);

            animator.Initialize();
            encounter.Initialize(body);
            shoulderVolley?.Initialize(health, encounter);
            attack.Initialize(animator, new GroundedBossAttackContext(transform, encounter, motor, ground, body,
                GetComponent<AgentMeleeHitHandler2D>(), animator.SetJumpAirborne, _attackRangeIndicator,
                _projectilePathIndicator, shoulderVolley != null ? shoulderVolley.RecordLanding : null));

            var states = new DemonSlimeStateFactory().CreateStates(new DemonSlimeStateData(animator)
            {
                Owner = transform,
                Ground = ground,
                MotorData = _motorData,
                Encounter = encounter,
                Movement = movement,
                Attack = attack,
                RecoveryAction = shoulderVolley,
                Health = health,
                AnimationEventSource = animationEvents
            });

            return new BossCombatRuntime
            {
                States = states,
                InitialState = typeof(DemonSlimeIdleState),
                Encounter = encounter,
                DeathAnimation = animator,
                MovementStop = movement,
                Attack = attack,
                RefreshSensors = ground.UpdateGroundedStatus
            };
        }
    }
}
