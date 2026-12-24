namespace ProjectRE
{
    /// <summary>Player 공격 전략 복제본이 초기화 때 받는 실행 참조.</summary>
    public sealed class PlayerAttackContext
    {
        public GroundedMotor2D Motor { get; }
        public IAgentCombatInput CombatInput { get; }
        public IComboAnimation Animator { get; }
        public AgentMeleeHitHandler2D HitHandler { get; }
        public GroundDetector GroundDetector { get; }
        public IAbilityQuery Abilities { get; }

        public PlayerAttackContext(GroundedMotor2D motor, IAgentCombatInput combatInput, IComboAnimation animator,
            AgentMeleeHitHandler2D hitHandler, GroundDetector groundDetector, IAbilityQuery abilities)
        {
            Motor = motor;
            CombatInput = combatInput;
            Animator = animator;
            HitHandler = hitHandler;
            GroundDetector = groundDetector;
            Abilities = abilities;
        }
    }
}
