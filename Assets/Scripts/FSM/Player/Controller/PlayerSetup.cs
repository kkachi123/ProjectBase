namespace ProjectRE
{
    using System;
    using System.Collections.Generic;
    using UnityEngine;

    /// <summary>Player의 입력·이동·공격 부품을 조립하고 Factory에 전달한다.</summary>
    [DisallowMultipleComponent]
    [RequireComponent(typeof(AgentImpactHandler), typeof(PlayerAnimator), typeof(PlayerInput))]
    [RequireComponent(typeof(AgentMeleeHitHandler2D), typeof(Stamina), typeof(PlayerDashHandler2D))]
    [RequireComponent(typeof(WallDetector), typeof(PlayerJumpRise2D), typeof(FallSpeedLimiter2D))]
    [RequireComponent(typeof(GroundDetector), typeof(GroundedMotor2D), typeof(PlayerAttackHandler))]
    public sealed class PlayerSetup : MonoBehaviour
    {
        [SerializeField] private PlayerMotorData _motorData;
        [Tooltip("월드 상태에서 해금돼야 Dash 전이를 허용하는 능력입니다.")]
        [SerializeField] private AbilityDefinition _dashAbility;
        [Tooltip("월드 상태에서 해금돼야 벽 붙기와 벽 점프를 허용하는 능력입니다.")]
        [SerializeField] private AbilityDefinition _wallJumpAbility;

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
            var wallDetector = GetComponent<WallDetector>();
            dash.Initialize(_motorData, ground, wallDetector);
            GetComponent<FallSpeedLimiter2D>().Initialize(_motorData);
            var jumpRise = GetComponent<PlayerJumpRise2D>();
            jumpRise.Initialize(_motorData, input);
            health.Damaged += jumpRise.Stop;
            var wallSlide = new WallSlideHandler2D(_motorData, motor, ground, wallDetector, input);
            var wallJump = new WallJumpHandler2D(_motorData, motor, jumpRise, ground);
            wallSlide.SlideStarted += wallJump.HandleSlideStarted;
            wallSlide.SlideStarted += _ => dash.ResetAirDashCount();
            GetComponent<AgentImpactHandler>().Initialize(motor, _motorData.knockbackForce);
            // Managers 없이 실행한 Scene에는 월드 상태가 없어 모든 능력을 허용한다.
            IAbilityQuery abilities = Managers.Instance != null ? Managers.Instance.World : new AllAbilitiesUnlocked();
            attack.Initialize(ground, stamina, motor, input, animator, GetComponent<AgentMeleeHitHandler2D>(), abilities);

            var states = new PlayerStateFactory().CreateStates(new PlayerStateFactoryData
            {
                PlayerAnimator = animator,
                Motor = motor,
                MovementHandler = movement,
                MovementInput = input,
                CombatInput = input,
                Health = health,
                GroundDetector = ground,
                JumpRise = jumpRise,
                JumpRequests = new JumpRequestBuffer(_motorData, input),
                LedgeJumpGrace = new LedgeJumpGrace(_motorData, ground, jumpRise),
                DashInput = input,
                DashHandler = dash,
                WallSlideHandler = wallSlide,
                WallJumpHandler = wallJump,
                AttackHandler = attack,
                AnimationEventSource = animationEvents,
                AttackStarter = attack,
                Abilities = abilities,
                DashAbility = _dashAbility,
                WallJumpAbility = _wallJumpAbility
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
