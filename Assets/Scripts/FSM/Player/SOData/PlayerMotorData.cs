namespace ProjectRE
{
    using UnityEngine;

    /// <summary>
    /// Player 전용 이동 수치 정의.
    /// GroundedMotorData의 지상 이동·점프 값에 Dash·벽 이동 수치 추가.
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

        [Header("Wall Settings")]
        [Tooltip("벽에 붙어 내려가는 속도입니다.")]
        [Min(0f)] public float wallSlideSpeed = 2f;
        [Tooltip("벽 점프로 위로 튕기는 힘입니다.")]
        [Min(0f)] public float wallJumpForce = 8f;
        [Tooltip("벽 점프로 벽 반대쪽으로 밀려나는 속도입니다.")]
        [Min(0f)] public float wallJumpHorizontalSpeed = 5f;
        [Tooltip("벽 점프 직후 방향 입력을 무시하는 시간(초)입니다. 벽 쪽 키를 누른 채 뛰어도 벽에서 떨어지게 합니다.")]
        [Min(0f)] public float wallJumpSteeringLockTime = 0.2f;
    }
}
