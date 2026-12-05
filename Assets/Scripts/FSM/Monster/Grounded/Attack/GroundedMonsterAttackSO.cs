namespace ProjectRE
{
    using UnityEngine;

    /// <summary>지상 공격 종료 전이가 읽는 실행 상태. 배후 준비 실패와 대상 상실을 구분한다.</summary>
    public enum GroundedMonsterAttackStatus { Preparing, Attacking, Completed, Failed, TargetLost }

    /// <summary>Monster 공격 설정·실행 계약. 진행 상태는 개체별 복제본에만 보관.</summary>
    public abstract class GroundedMonsterAttackSO : AgentAttackSO, IAttackDataSource
    {
        public AttackData Data;
        [Tooltip("추적을 멈추고 이 공격을 선택할 수 있는 최대 수평 거리입니다.")]
        public float AttackDistance = 1.8f;
        [Tooltip("이 공격의 모션이 정상 종료된 뒤 다음 공격까지 기다리는 시간(초)입니다.")]
        public float AttackInterval = 1f;
        public GroundedMonsterAttackStatus Status { get; protected set; }

        string IAttackDataSource.AttackDataFieldName => nameof(Data);
        AttackBoxOffsetMode IAttackDataSource.BoxOffsetMode => AttackBoxOffsetMode.MirrorHorizontal;

        /// <summary>복제본에 실행 참조·모션 진입값 주입.</summary>
        public abstract void Initialize(GroundedMotor2D motor, GroundedMovementHandler2D movement,
            GroundedMonsterTargetHandler target, GroundedMonsterAnimator animator, AgentMeleeHitHandler2D hitHandler,
            float arrivalDistance, int animatorAttackType);
        public abstract void Begin();
        public abstract void Execute(float deltaTime);
        public abstract void OnAttackFrame(int intParameter);
        public abstract void OnAnimationEnd();
        public abstract void End();
    }
}
