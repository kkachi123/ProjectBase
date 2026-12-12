namespace ProjectRE
{
    using UnityEngine;

    /// <summary>Player 공격 수치·실행 계약. 원본은 설정, 복제본은 개체별 실행에 사용.</summary>
    public abstract class PlayerAttackSO : AgentAttackSO, IAttackBoxSource
    {
        [Tooltip("공격 상태에 진입할 때 한 번 소모하는 스태미나입니다.")]
        [SerializeField] private float _usedStamina;

        public float UsedStamina => _usedStamina;
        AttackBoxOffsetMode IAttackBoxSource.BoxOffsetMode => AttackBoxOffsetMode.MirrorHorizontal;

        /// <summary>복제본에 실행 의존성 주입. 사용하는 참조만 구현별 보관.</summary>
        public abstract void Initialize(PlayerAttackContext context);
        /// <summary>전략 고유 사용 제한. 스태미나 외 조건이 없으면 항상 시작 가능.</summary>
        public virtual bool CanStart => true;
        public abstract void Begin();
        public abstract void OnAttackFrame(int attackStep);
        public abstract void End();
    }
}
