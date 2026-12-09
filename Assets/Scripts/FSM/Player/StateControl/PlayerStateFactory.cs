namespace ProjectRE
{
    using System;
    using System.Collections.Generic;

    /// <summary>Player 전용 State 구성에 필요한 공통·전용 의존성 전달.</summary>
    public class PlayerStateFactoryData : GroundedStateFactoryData
    {
        public IAgentMovementInput MovementInput { get; set; }
        public IAgentCombatInput CombatInput { get; set; }
        public IAttackStarter AttackStarter { get; set; }
        /// <summary>공통 Animator 참조의 PlayerAnimator 타입 접근·주입.</summary>
        public PlayerAnimator PlayerAnimator
        {
            get => (PlayerAnimator)Animator;
            set => Animator = value;
        }
        public GroundDetector GroundDetector { get; set; }
        public IAgentJumpInput JumpInput { get; set; }
        public IAgentDashInput DashInput { get; set; }
        public PlayerDashHandler2D DashHandler { get; set; }
        public PlayerAttackHandler AttackHandler { get; set; }
        public IAbilityQuery Abilities { get; set; }
        public AbilityDefinition DashAbility { get; set; }
    }

    /// <summary>Player 전용 State를 생성하고 입력 이벤트·접지·모션 종료에 따른 전이를 구성한다.</summary>
    public class PlayerStateFactory : AgentStateFactory<PlayerStateFactoryData>
    {
        protected override void AddAgentStates(PlayerStateFactoryData data, Dictionary<Type, AgentStateBase> states)
        {
            states.Add(typeof(GroundedState), new GroundedState(data.PlayerAnimator, data.MovementHandler, data.MovementInput));
            states.Add(typeof(JumpState), new JumpState(data.PlayerAnimator, data.PlayerAnimator, data.MovementHandler, data.MovementInput));
            states.Add(typeof(FallState), new FallState(data.PlayerAnimator, data.PlayerAnimator, data.MovementHandler, data.MovementInput));
            states.Add(typeof(DashState), new DashState(data.PlayerAnimator, data.DashHandler));
            states.Add(typeof(AttackState), new PlayerAttackState(data.PlayerAnimator, data.AttackHandler));
        }

        protected override void ConfigureTransitions(PlayerStateFactoryData data, Dictionary<Type, AgentStateBase> states)
        {
            // Dash는 해금 능력이다. 해금 전 입력은 소비만 하고 전이하지 않는다.
            ITransitionRule Dash() =>
                new AbilityGatedTransition(new DashTransition(data.DashInput, data.DashHandler), data.Abilities, data.DashAbility);

            // 각 State에서는 먼저 등록한 규칙부터 평가한다. 지상에서는 피격을 행동 입력보다 우선한다.
            var grounded = states[typeof(GroundedState)];
            grounded.AddTransition(new GetHitTransition(data.Health.CurrentHealth));
            grounded.AddTransition(Dash());
            grounded.AddTransition(new JumpTransition(data.JumpInput, data.GroundDetector));
            grounded.AddTransition(new AttackTransition(data.CombatInput, data.AttackStarter));
            grounded.AddTransition(new ConditionTransition(typeof(FallState),
                () => !data.GroundDetector.IsGrounded && data.Motor.VerticalVelocity < 0f));

            var jump = states[typeof(JumpState)];
            jump.AddTransition(new GetHitTransition(data.Health.CurrentHealth));
            jump.AddTransition(Dash());
            jump.AddTransition(new ConditionTransition(typeof(FallState), () => data.Motor.VerticalVelocity <= 0f));
            jump.AddTransition(new AttackTransition(data.CombatInput, data.AttackStarter));

            var fall = states[typeof(FallState)];
            fall.AddTransition(new GetHitTransition(data.Health.CurrentHealth));
            fall.AddTransition(Dash());
            // 착지 시 수직 속도 오차 허용.
            fall.AddTransition(new ConditionTransition(typeof(GroundedState),
                () => data.GroundDetector.IsGrounded && data.Motor.VerticalVelocity <= 0.01f));
            fall.AddTransition(new AttackTransition(data.CombatInput, data.AttackStarter));

            var attack = states[typeof(AttackState)];
            attack.AddTransition(new GetHitTransition(data.Health.CurrentHealth));
            // 공격 시작 위치와 상관없이 종료 신호를 소비하는 순간의 접지 상태로 복귀한다.
            attack.AddTransition(new AnimationEndTransition(data.AnimationEventSource,
                () => data.GroundDetector.IsGrounded ? typeof(GroundedState) : typeof(FallState)));

            var dash = states[typeof(DashState)];
            dash.AddTransition(new GetHitTransition(data.Health.CurrentHealth));
            dash.AddTransition(new ConditionTransition(typeof(GroundedState),
                () => data.DashHandler.IsCompleted && data.GroundDetector.IsGrounded));
            dash.AddTransition(new ConditionTransition(typeof(FallState),
                () => data.DashHandler.IsCompleted && !data.GroundDetector.IsGrounded));

            var hit = states[typeof(HitState)];
            hit.AddTransition(new DeathTransition(data.Health.IsDead));
            hit.AddTransition(new AnimationEndTransition(data.AnimationEventSource, typeof(GroundedState)));
        }
    }
}
