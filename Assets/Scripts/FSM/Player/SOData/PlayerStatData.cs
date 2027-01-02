namespace ProjectRE
{
    using UnityEngine;

    [CreateAssetMenu(fileName = "PlayerStats", menuName = "Player/Stats")]
    public sealed class PlayerStatData : AgentStatData
    {
        [Header("피격")]
        [Min(0f)]
        [Tooltip("피해를 받은 뒤 후속 타격을 막는 게임 시간(초)입니다. 0이면 비활성화합니다.")]
        public float hitInvulnerabilityDuration = 0.5f;
    }
}
