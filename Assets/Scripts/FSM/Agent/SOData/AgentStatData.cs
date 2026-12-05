namespace ProjectRE
{
using UnityEngine;

[CreateAssetMenu(fileName = "AgentStats", menuName = "Agent/Stats")]
public class AgentStatData : ScriptableObject
{
    public float maxHealth = 10f;
    [Header("플레이어 스태미나")]
    public float maxStamina = 10f;
    [Tooltip("초당 회복하는 스태미나입니다.")]
    public float staminaRegenRate = 1f;
}
}
