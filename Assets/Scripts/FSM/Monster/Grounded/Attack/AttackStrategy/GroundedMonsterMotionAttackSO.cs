namespace ProjectRE
{
    using UnityEngine;

    /// <summary>제자리에서 대상을 향해 공격 모션을 켜고 끄는 지상 공격의 공통 진행.</summary>
    public abstract class GroundedMonsterMotionAttackSO : GroundedMonsterAttackSO
    {
        protected GroundedMonsterTargetHandler Target { get; private set; }
        protected GroundedMonsterAnimator Animator { get; private set; }
        protected GroundedMotor2D Motor { get; private set; }
        private int _animatorAttackType;

        public override void Initialize(GroundedMonsterAttackContext context, int animatorAttackType)
        {
            Motor = context.Motor;
            Target = context.Target;
            Animator = context.Animator;
            _animatorAttackType = animatorAttackType;
        }

        /// <summary>이동 없이 방향 정렬 후 공격 모션 시작.</summary>
        public override void Begin()
        {
            Motor.Move(new Vector2(Mathf.Sign(Target.DeltaX), 0f), 0f);
            Animator.SetGrounded(false);
            Animator.SetMoveSpeed(0f);
            Animator.SetAttackType(_animatorAttackType);
            Animator.SetAttack(true);
            Status = GroundedMonsterAttackStatus.Attacking;
        }

        /// <summary>준비 중 Event는 무시하고 실제 공격 모션 종료만 기록.</summary>
        public override void OnAnimationEnd()
        {
            if (Status == GroundedMonsterAttackStatus.Attacking)
                Status = GroundedMonsterAttackStatus.Completed;
        }

        /// <summary>정상 종료·중단 공통 이동·모션 정리.</summary>
        public override void End()
        {
            Motor.StopHorizontal();
            Animator.SetAttack(false);
            Animator.SetAttackType(0);
        }
    }
}
