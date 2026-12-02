namespace ProjectRE
{
using System;
using UnityEngine;

[Serializable]
public struct AttackData
{
    public float damage;
    [Tooltip("공격 원점에서 타격 사각형 중심까지의 오프셋입니다. 근접 공격은 X를 시선에 맞춰 반전하고, 비행 사각형 돌진은 공격 방향으로 회전합니다.")]
    public Vector2 offset;
    [Tooltip("사각형 타격 범위의 전체 가로·세로 길이입니다.")]
    public Vector2 size;

    [Tooltip("플레이어가 공격 상태에 진입할 때 소모하는 스태미나입니다. 콤보는 첫 단계의 값만 사용합니다.")]
    public float usedStamina;
}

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
