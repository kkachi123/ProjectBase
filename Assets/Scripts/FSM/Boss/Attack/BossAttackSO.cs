namespace ProjectRE
{
    using UnityEngine;

    /// <summary>보스 공격 후보·회복 설정과 개체별 전략의 실행 계약.</summary>
    public abstract class BossAttackSO : AgentAttackSO
    {
        [Header("공격 발동과 회복")]
        [Tooltip("이 공격을 선택할 수 있는 최대 거리입니다.")]
        [SerializeField, Min(0f)] private float _maxDistance;
        [Tooltip("공격 완료 후 회복 상태의 지속 시간(초)입니다.")]
        [SerializeField, Min(0f)] private float _recoveryDuration;
        [Tooltip("회복 진입 후 이 공격을 다시 선택하기까지의 시간(초)입니다.")]
        [SerializeField, Min(0f)] private float _cooldown;

        internal float MaxDistance => _maxDistance;
        internal float RecoveryDuration => _recoveryDuration;
        internal float Cooldown => _cooldown;
        internal bool IsComplete { get; private set; }

        internal void Begin(float direction)
        {
            IsComplete = false;
            OnBegin(direction);
        }

        protected abstract void OnBegin(float direction);
        internal abstract void OnFrame(int cue);
        internal virtual void FixedExecute(float deltaTime) { }
        internal abstract void End();

        /// <summary>실행당 한 번만 완료로 표시한다. 완료된 전략은 회복 전이의 대상이 된다.</summary>
        protected bool TryComplete()
        {
            if (IsComplete)
                return false;

            IsComplete = true;
            return true;
        }
    }
}
