namespace ProjectRE
{
    using UnityEngine;

    /// <summary>
    /// Player 전용 이동 수치 정의.
    /// GroundedMotorData의 이동 값에 점프·Dash·벽 이동 수치 추가.
    /// </summary>
    [CreateAssetMenu(fileName = "PlayerMotorData", menuName = "Player/Motor Data")]
    public class PlayerMotorData : GroundedMotorData
    {
        [Header("Jump Settings")]
        [Tooltip("점프 키를 누르는 동안 오르는 속도입니다. 벽 점프도 같은 속도로 오릅니다.")]
        [Min(0f)] public float jumpSpeed = 8.75f;
        [Tooltip("키를 바로 떼도 이 시간(초)만큼은 오릅니다. 가장 낮은 점프의 높이를 정합니다.")]
        [Min(0f)] public float minJumpRiseTime = 0.06f;
        [Tooltip("키를 계속 눌러 일정한 속도로 오를 수 있는 최대 시간(초)입니다.")]
        [Min(0f)] public float maxJumpRiseTime = 0.23f;
        [Tooltip("떨어지는 최고 속도입니다.")]
        [Min(0f)] public float maxFallSpeed = 15f;
        [Tooltip("착지하기 이 시간(초) 전에 누른 점프까지 받아 줍니다.")]
        [Min(0f)] public float jumpBufferTime = 0.1f;
        [Tooltip("발판을 걸어서 벗어난 뒤 이 시간(초) 안에는 점프할 수 있습니다.")]
        [Min(0f)] public float ledgeJumpGraceTime = 0.1f;

        [Header("Dash Settings")]
        [Min(0f)] public float dashSpeed = 12f;
        [Tooltip("대시 1회의 최대 이동 거리입니다. 전방에 벽이 있으면 일찍 끝납니다.")]
        [Min(0f)] public float dashDistance = 5f;
        [Tooltip("한 번 뜬 뒤 착지할 때까지 사용할 수 있는 공중 대시 횟수입니다.")]
        [Min(0)] public int maxAirDashCount = 1;

        [Header("Wall Settings")]
        [Tooltip("벽 타기를 할 수 있는 레이어입니다. 막기만 하는 벽은 여기에 없는 레이어에 둡니다.")]
        public LayerMask climbableLayers;
        [Tooltip("벽에 붙어 내려가는 속도입니다.")]
        [Min(0f)] public float wallSlideSpeed = 2f;
        [Tooltip("벽 점프로 벽 반대쪽으로 밀려나는 속도입니다.")]
        [Min(0f)] public float wallJumpHorizontalSpeed = 5f;
        [Tooltip("벽 점프 직후 방향 입력을 무시하는 시간(초)입니다. 벽 쪽 키를 누른 채 뛰어도 벽에서 떨어지게 합니다.")]
        [Min(0f)] public float wallJumpSteeringLockTime = 0.2f;
        [Tooltip("벽에서 떨어진 뒤 이 시간(초) 안에는 벽 점프할 수 있습니다.")]
        [Min(0f)] public float wallJumpGraceTime = 0.12f;
    }
}
