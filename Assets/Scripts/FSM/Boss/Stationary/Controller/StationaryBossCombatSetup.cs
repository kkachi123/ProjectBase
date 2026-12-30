namespace ProjectRE
{
    using UnityEngine;

    /// <summary>걷지 않는 보스의 부품과 Factory를 공용 보스 실행에 연결한다.</summary>
    [RequireComponent(typeof(StationaryBossAnimator), typeof(BossWarpMotor2D), typeof(Collider2D))]
    [RequireComponent(typeof(BossEncounter), typeof(BossAttackHandler), typeof(BossEngagement))]
    public sealed class StationaryBossCombatSetup : BossCombatSetup
    {
        /// <summary>접지 없이 대기 모션만으로 공격을 시작하도록 조건을 전달한다.</summary>
        internal override BossCombatRuntime Build(Health health, IAnimationEventSource animationEvents)
        {
            var animator = GetComponent<StationaryBossAnimator>();
            var motor = GetComponent<BossWarpMotor2D>();
            var encounter = GetComponent<BossEncounter>();
            var engagement = GetComponent<BossEngagement>();
            var attack = GetComponent<BossAttackHandler>();

            animator.Initialize();
            encounter.Initialize(GetComponent<Collider2D>());
            attack.Initialize(animator, new BossAttackContext(transform, encounter, health));

            var states = new BossStateFactory().CreateStates(new BossStateData(animator, motor)
            {
                Owner = transform,
                CombatAnimation = animator,
                CanStartAttack = () => animator.CanStartAttack,
                CanStagger = () => false,
                Encounter = encounter,
                Engagement = engagement,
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
                RefreshSensors = () => { }
            };
        }
    }
}
