namespace ProjectRE
{
    using UnityEngine;

    [CreateAssetMenu(fileName = "PlayerStats", menuName = "Player/Stats")]
    public sealed class PlayerStatData : AgentStatData
    {
        [Header("스태미나")]
        public float maxStamina = 10f;
        [Tooltip("초당 회복하는 스태미나입니다.")]
        public float staminaRegenRate = 1f;

        [Header("피격")]
        [Min(0f)]
        [Tooltip("피해를 받은 뒤 후속 타격을 막는 게임 시간(초)입니다. 0이면 비활성화합니다.")]
        public float hitInvulnerabilityDuration = 0.5f;
    }
}
