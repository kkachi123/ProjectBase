namespace ProjectRE
{
    using System;
    using System.Collections.Generic;
    using UnityEngine;

    /// <summary>Player의 입력·이동·공격 부품을 조립하고 Factory에 전달한다.</summary>
    [DisallowMultipleComponent]
    [RequireComponent(typeof(AgentImpactHandler), typeof(PlayerAnimator), typeof(PlayerInput))]
    [RequireComponent(typeof(AgentMeleeHitHandler2D), typeof(Stamina), typeof(PlayerDashHandler2D))]
    [RequireComponent(typeof(WallDetector))]
    [RequireComponent(typeof(GroundDetector), typeof(GroundedMotor2D), typeof(PlayerAttackHandler))]
    public sealed class PlayerSetup : MonoBehaviour
    {
        [SerializeField] private PlayerMotorData _motorData;

        internal PlayerRuntime Build(PlayerStatData stats, Health health, IAnimationEventSource animationEvents)
        {
            health.ConfigureHitInvulnerability(stats.hitInvulnerabilityDuration);
            var ground = GetComponent<GroundDetector>();
            var motor = GetComponent<GroundedMotor2D>();
            var movement = new GroundedMovementHandler2D(motor, _motorData);
            var attack = GetComponent<PlayerAttackHandler>();
            var animator = GetComponent<PlayerAnimator>();
            animator.Initialize();
            var stamina = GetComponent<Stamina>();
            stamina.Initialize(stats.maxStamina, stats.staminaRegenRate);

            var input = GetComponent<PlayerInput>();
            var dash = GetComponent<PlayerDashHandler2D>();
            dash.Initialize(_motorData, ground, GetComponent<WallDetector>());
            GetComponent<AgentImpactHandler>().Initialize(motor, _motorData.knockbackForce);
            attack.Initialize(ground, stamina, motor, input, animator, GetComponent<AgentMeleeHitHandler2D>());

            var states = new PlayerStateFactory().CreateStates(new PlayerStateFactoryData
            {
                PlayerAnimator = animator,
                Motor = motor,
                MovementHandler = movement,
                MovementInput = input,
                CombatInput = input,
                Health = health,
                GroundDetector = ground,
                JumpInput = input,
                DashInput = input,
                DashHandler = dash,
                AttackHandler = attack,
                AnimationEventSource = animationEvents,
                AttackStarter = attack
            });

            return new PlayerRuntime
            {
                States = states,
                InitialState = typeof(GroundedState),
                Ground = ground,
                Attack = attack,
                Stamina = stamina
            };
        }
    }

    internal sealed class PlayerRuntime
    {
        internal Dictionary<Type, AgentStateBase> States { get; set; }
        internal Type InitialState { get; set; }
        internal GroundDetector Ground { get; set; }
        internal PlayerAttackHandler Attack { get; set; }
        internal Stamina Stamina { get; set; }
    }
}
