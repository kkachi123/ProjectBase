namespace ProjectRE
{
    using UnityEngine;

    /// <summary>비행 공격에 바인딩된 Player 몸통 Collider 제공.</summary>
    public class FlyingMonsterTargetHandler : MonsterTargetHandler
    {
        public Collider2D BodyCollider => PlayerCollider;

        public FlyingMonsterTargetHandler(PlayerDetector detector) : base(detector) { }
    }
}
