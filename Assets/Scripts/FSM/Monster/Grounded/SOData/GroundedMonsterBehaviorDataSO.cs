namespace ProjectRE
{
    using UnityEngine;

    /// <summary>지상 일반 Monster의 순찰·대상 상실·도착·높이·버티기 설정.</summary>
    [CreateAssetMenu(fileName = "MonsterBehaviorData", menuName = "ProjectRE/Monster/Behavior Data")]
    public class GroundedMonsterBehaviorDataSO : ScriptableObject
    {
        [Header("순찰")]
        [Tooltip("최초 위치에서 좌우로 순찰 목적지를 뽑는 최대 수평 거리입니다.")]
        public float PatrolRadius = 2f;
        public float PatrolWaitMin = 1f;
        public float PatrolWaitMax = 2f;
        [Header("추적과 복귀")]
        [Tooltip("교전 중 대상을 놓친 뒤 복귀를 시작하기까지 기다리는 시간(초)입니다.")]
        public float LostTargetWait = 1.5f;
        [Tooltip("순찰·복귀·배후 접근에서 도착으로 처리할 수평 오차입니다.")]
        public float ArrivalDistance = 0.15f;
        [Tooltip("추적을 허용하는 몬스터와 플레이어 몸통 Collider 하단의 최대 높이 차이입니다.")]
        public float MaxTargetHeightDifference = 1f;
        [Header("전투")]
        [Tooltip("켜면 공격 중에 맞아도 피격 모션으로 끊기지 않습니다. 사망은 그대로 적용됩니다.")]
        public bool KeepsAttackingWhenHit;
    }
}
