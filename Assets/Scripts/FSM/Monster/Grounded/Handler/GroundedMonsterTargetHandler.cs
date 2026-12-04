namespace ProjectRE
{
    using UnityEngine;

    /// <summary>감지된 Player의 허용 높이와 수평 거리.</summary>
    public class GroundedMonsterTargetHandler : MonsterTargetHandler
    {
        private readonly Collider2D _bodyCollider;
        private readonly float _maxHeightDifference;

        public float DeltaX => Root.position.x - _bodyCollider.transform.position.x;

        public GroundedMonsterTargetHandler(PlayerDetector detector, Collider2D bodyCollider, float maxHeightDifference)
            : base(detector)
        {
            _bodyCollider = bodyCollider;
            _maxHeightDifference = maxHeightDifference;
        }

        protected override bool CanTrackDetectedTarget() =>
            Mathf.Abs(PlayerCollider.bounds.min.y - _bodyCollider.bounds.min.y) <= _maxHeightDifference;
    }
}
