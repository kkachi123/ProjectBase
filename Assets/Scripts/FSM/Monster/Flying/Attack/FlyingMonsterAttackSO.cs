namespace ProjectRE
{
    using UnityEngine;

    /// <summary>개체별 비행 공격 설정·실행.</summary>
    public abstract class FlyingMonsterAttackSO : ScriptableObject
    {
        public AttackData Data;
        [Tooltip("몬스터와 대상의 위치를 기준으로 이 공격을 선택할 수 있는 최대 2D 거리입니다.")]
        public float AttackDistance = 2f;
        [Tooltip("이 공격 이후 다음 공격까지 기다리는 시간(초)입니다. 후퇴에 진입하면 후퇴 상태 종료부터 계산합니다.")]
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
