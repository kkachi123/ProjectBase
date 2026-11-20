namespace ProjectRE
{
    using UnityEngine;

    /// <summary>개체별 비행 공격 설정·실행.</summary>
    public abstract class FlyingMonsterAttackSO : ScriptableObject
    {
        public AttackData Data;
        public float AttackDistance = 2f;
        public float AttackInterval = 1.5f;
        protected FlyingMonsterAttackContext Context;
        protected int AnimatorType;
        protected Vector2 Direction;
        public bool Completed { get; protected set; }

        public virtual void Initialize(FlyingMonsterAttackContext context, int animatorType)
        {
            Context = context;
            AnimatorType = animatorType;
        }

        // 현재 공격 방향 고정과 모션 시작.
        public virtual void Begin(Vector2 direction)
        {
            Completed = false;
            Direction = direction;
            Context.Movement.Stop();
            Context.Motor.Face(direction.x);
            Context.Animator.SetAttackPhase(0);
            Context.Animator.SetAttackType(AnimatorType);
            Context.Animator.SetAttack(true);
        }

        public virtual void Execute(float deltaTime) { }
        public virtual void FixedExecute(float deltaTime) { }
        public virtual void OnFrame(int parameter) { }
        public virtual void OnAnimationEnd() => Completed = true;

        // 정상 종료·중단 시 공통 표현 정리.
        public virtual void End()
        {
            Context.Movement.Stop();
            Context.RestoreTargetCollision();
            Context.Indicator.Hide();
            Context.Animator.SetAttack(false);
            Context.Animator.SetAttackType(0);
            Context.Animator.SetAttackPhase(0);
        }
    }
}
