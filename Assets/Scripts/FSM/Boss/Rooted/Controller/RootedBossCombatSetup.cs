namespace ProjectRE
{
    using UnityEngine;

    /// <summary>한자리에 고정되어 돌아서지 않는 보스의 부품과 Factory를 공용 보스 실행에 연결한다.</summary>
    [RequireComponent(typeof(BossAnimator), typeof(BossEncounter), typeof(AgentMeleeHitHandler2D))]
    [RequireComponent(typeof(BossAttackHandler), typeof(BossEngagement))]
    public sealed class RootedBossCombatSetup : BossCombatSetup
    {
        /// <summary>공격을 대기 모션에서만 시작하도록 조건을 전달한다. 고정된 보스는 항상 바닥에 있다.</summary>
        internal override BossCombatRuntime Build(Health health, IAnimationEventSource animationEvents)
        {
            var animator = GetComponent<BossAnimator>();
            var encounter = GetComponent<BossEncounter>();
            var engagement = GetComponent<BossEngagement>();
            var attack = GetComponent<BossAttackHandler>();
            var movement = new NoMovement();

            animator.Initialize();
            attack.Initialize(animator, new BossAttackContext(transform, encounter, health));

            var states = new BossStateFactory().CreateStates(new BossStateData(animator, movement)
            {
                Owner = transform,
                CombatAnimation = animator,
                CanStartAttack = () => animator.CanStartAttack,
                IsOnFloor = () => true,
                StaggerHealthPercent = StaggerHealthPercent,
                StaggerDuration = StaggerDuration,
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
                MovementStop = movement,
                Attack = attack,
                RefreshSensors = () => { }
            };
        }

        /// <summary>고정된 보스에는 멈출 이동이 없다.</summary>
        private sealed class NoMovement : IAgentMovementStop
        {
            public void Stop() { }
        }
    }
}
