namespace ProjectRE
{
    using UnityEngine;

    /// <summary>맞은 대상을 뚫고 끝까지 지나가는 돌진.</summary>
    [CreateAssetMenu(fileName = "FlyingPierceRushAttack", menuName = "ProjectRE/Monster/Flying Pierce Rush")]
    public class FlyingPierceRushAttackSO : FlyingRushAttackSO
    {
        protected override bool StopsOnHit => false;

        // 내려오다 막히면 남은 거리를 수평으로 이어 간다. 막은 것이 옆벽이면 다음 물리 갱신에서 멈춘다.
        protected override bool TryContinueWhenBlocked()
        {
            if (Direction.y >= 0f || Direction.x == 0f) return false;
            Direction = Direction.x > 0f ? Vector2.right : Vector2.left;
            return true;
        }
    }
}
