namespace ProjectRE
{
    using UnityEngine;

    internal enum BossAttackResult
    {
        Running,
        Completed,
        LandingTimedOut
    }

    /// <summary>보스의 개체별 공격 전략 실행과 종료 계약.</summary>
    public abstract class BossAttackSO : EnemyAttackSO
    {
        [SerializeField, Tooltip("주 공격의 타격 직후 실행할 후속 공격입니다.")]
        private BossFollowUpAttackSO _followUpAttack;

        private BossAttackContext _attackContext;

        protected BossFollowUpAttackSO FollowUpAttack => _followUpAttack;
        protected float AttackDirection { get; private set; }
        internal BossAttackResult Result { get; private set; }
        internal float FinishedAt { get; private set; }
        internal bool IsComplete => Result != BossAttackResult.Running;

        /// <summary>복제 전에 보스의 실행 구성과 호환되는지 확인한다.</summary>
        internal virtual bool CanEquip(BossAttackContext context) => true;

        /// <summary>장착 원본에서 만든 개체별 실행 SO에 참조를 연결한다.</summary>
        internal void Initialize(BossAttackContext context)
        {
            _attackContext = context;
            OnInitialize(context);
        }

        private protected virtual void OnInitialize(BossAttackContext context) { }

        /// <summary>결과를 실행 중으로 초기화하고 이번 공격에 사용할 방향을 전달한다.</summary>
        internal void Begin(float direction)
        {
            Result = BossAttackResult.Running;
            AttackDirection = direction;
            OnBegin(direction);
        }

        protected abstract void OnBegin(float direction);

        /// <summary>타격을 처리한 전략에서 장착한 후속 공격을 실행한다.</summary>
        protected void ExecuteFollowUp()
        {
            if (!_attackContext.Health.IsDead.Value)
                _followUpAttack?.Execute(_attackContext, AttackDirection);
        }

        /// <summary>실행당 한 번만 완료로 표시한다.</summary>
        protected bool TryComplete() => TryFinish(BossAttackResult.Completed);

        /// <summary>공격이 끝날 때 결과와 종료 시각을 한 번 기록한다.</summary>
        private protected bool TryFinish(BossAttackResult result)
        {
            if (IsComplete)
                return false;

            Result = result;
            FinishedAt = Time.time;
            return true;
        }
    }
}
