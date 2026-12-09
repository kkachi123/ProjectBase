namespace ProjectRE
{
    /// <summary>지상 몬스터 공격 전략 복제본이 초기화 때 받는 실행 참조.</summary>
    public sealed class GroundedMonsterAttackContext
    {
        public GroundedMotor2D Motor { get; }
        public GroundedMovementHandler2D Movement { get; }
        public GroundedMonsterTargetHandler Target { get; }
        public GroundedMonsterAnimator Animator { get; }
        public AgentMeleeHitHandler2D HitHandler { get; }
        public float ArrivalDistance { get; }

        public GroundedMonsterAttackContext(GroundedMotor2D motor, GroundedMovementHandler2D movement,
            GroundedMonsterTargetHandler target, GroundedMonsterAnimator animator, AgentMeleeHitHandler2D hitHandler,
            float arrivalDistance)
        {
            Motor = motor;
            Movement = movement;
            Target = target;
            Animator = animator;
            HitHandler = hitHandler;
            ArrivalDistance = arrivalDistance;
        }
    }
}
