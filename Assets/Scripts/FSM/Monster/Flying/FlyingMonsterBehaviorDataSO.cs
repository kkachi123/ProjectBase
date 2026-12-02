namespace ProjectRE
{
    using UnityEngine;

    /// <summary>비행 Monster 행동 설정.</summary>
    [CreateAssetMenu(fileName = "FlyingMonsterBehaviorData", menuName = "ProjectRE/Monster/Flying Behavior Data")]
    public class FlyingMonsterBehaviorDataSO : ScriptableObject
    {
        [Header("순찰")]
        [Tooltip("최초 위치를 중심으로 순찰 목적지를 뽑는 원의 반지름입니다.")]
        public float PatrolRadius = 2f;
        public float PatrolWaitMin = 1f;
        public float PatrolWaitMax = 2f;
        [Header("추적과 복귀")]
        [Tooltip("대상을 놓친 뒤 최초 위치로 복귀하기까지 기다리는 시간(초)입니다.")]
        public float LostTargetWait = 1.5f;
        [Tooltip("순찰·복귀 목적지에 도착했다고 판단하는 2D 거리입니다.")]
        public float ArrivalDistance = 0.15f;
        public float ChaseSpeed = 4.5f;

        [Header("공격 후 후퇴")]
        public float RetreatSpeed = 6f;
        [Tooltip("후퇴 시작 위치에서 처음 정한 방향으로 이동할 최대 거리입니다.")]
        public float RetreatDistance = 2f;
        [Tooltip("후퇴 이동을 종료하는 제한 시간(초)입니다. 벽을 만나거나 거리를 채우면 먼저 끝납니다.")]
        public float RetreatMaxTime = 1f;
    }
}
