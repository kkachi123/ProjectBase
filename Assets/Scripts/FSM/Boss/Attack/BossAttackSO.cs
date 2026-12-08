namespace ProjectRE
{
    using UnityEngine;

    /// <summary>보스 공격 후보·쿨타임 설정과 개체별 전략의 실행 계약.</summary>
    public abstract class BossAttackSO : EnemyAttackSO
    {
        [Header("공격 발동")]
        [Tooltip("이 공격을 선택할 수 있는 최대 거리입니다.")]
        [SerializeField, Min(0f)] private float _maxDistance;
        [Tooltip("공격 완료 후 이 공격을 다시 선택하기까지의 시간(초)입니다.")]
        [SerializeField, Min(0f)] private float _cooldown;
        [SerializeField, Tooltip("공격 모션이 정상적으로 끝나면 실행할 후속 공격입니다.")]
        private BossFollowUpAttackSO _followUpAttack;

        public override float MaxAttackDistance => _maxDistance;
        internal float Cooldown => _cooldown;
        internal BossFollowUpAttackSO FollowUpAttack => _followUpAttack;
        internal bool IsComplete { get; private set; }

        /// <summary>복제 전에 보스의 실행 구성과 호환되는지 확인한다.</summary>
        internal virtual bool CanEquip(BossAttackContext context) => true;

        /// <summary>장착 원본에서 만든 개체별 실행 SO에 참조를 연결한다.</summary>
        internal virtual void Initialize(BossAttackContext context) { }

        internal void Begin(float direction)
        {
            IsComplete = false;
            OnBegin(direction);
        }

        protected abstract void OnBegin(float direction);

        /// <summary>실행당 한 번만 완료로 표시한다.</summary>
        protected bool TryComplete()
        {
            if (IsComplete)
                return false;

            IsComplete = true;
            return true;
        }
    }
}
