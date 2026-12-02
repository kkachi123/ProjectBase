namespace ProjectRE
{
    using UnityEngine;

    /// <summary>
    /// Player 전용 이동 수치 정의.
    /// GroundedMotorData의 지상 이동·점프 값에 Dash 수치 추가.
    /// </summary>
    [CreateAssetMenu(fileName = "PlayerMotorData", menuName = "Player/Motor Data")]
    public class PlayerMotorData : GroundedMotorData
    {
        [Header("Dash Settings")]
        [Min(0f)] public float dashSpeed = 12f;
        [Tooltip("대시 1회의 최대 이동 거리입니다. 전방에 벽이 있으면 일찍 끝납니다.")]
        [Min(0f)] public float dashDistance = 5f;
        [Tooltip("한 번 뜬 뒤 착지할 때까지 사용할 수 있는 공중 대시 횟수입니다.")]
        [Min(0)] public int maxAirDashCount = 1;
    }
}
