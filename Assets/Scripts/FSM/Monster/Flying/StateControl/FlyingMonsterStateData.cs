namespace ProjectRE
{
    using UnityEngine;

    /// <summary>비행 State가 사용하는 개체별 복귀 지점, 행동 설정과 Handler 참조.</summary>
    public class FlyingMonsterStateData : FlyingStateFactoryData
    {
        public Transform Owner { get; set; }
        public Vector2 Home { get; set; }
        public FlyingMonsterBehaviorDataSO Behavior { get; set; }
        public FlyingMonsterTargetHandler Target { get; set; }
        public FlyingMonsterAttackHandler Attack { get; set; }
        public float MoveSpeed { get; set; }
        public FlyingMonsterAnimator FlyingAnimator => (FlyingMonsterAnimator)Animator;

        // 목적지까지 마지막 이동 속도 제한.
        public void MoveTowards(Vector2 destination, float deltaTime) => MoveTowards(destination, deltaTime, MoveSpeed);

        public void MoveTowards(Vector2 destination, float deltaTime, float speed)
        {
            Vector2 delta = destination - (Vector2)Owner.position;
            float distance = delta.magnitude;
            float maxDistance = speed * deltaTime;
            MovementHandler.HandleMove(distance > 0f && maxDistance > 0f
                ? delta / distance * Mathf.Min(1f, distance / maxDistance) : Vector2.zero, speed);
        }
    }
}
