namespace ProjectRE
{
    using UnityEngine;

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

        protected bool TryComplete()
        {
            if (IsComplete)
                return false;

            IsComplete = true;
            return true;
        }
    }
}
