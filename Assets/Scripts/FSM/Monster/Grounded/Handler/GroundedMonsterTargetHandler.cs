namespace ProjectRE
{
    using UnityEngine;

    /// <summary>감지된 Player의 허용 높이와 수평 거리.</summary>
    public class GroundedMonsterTargetHandler : MonsterTargetHandler
    {
        private readonly Collider2D _bodyCollider;
        private readonly float _maxHeightDifference;

        /// <summary>유효 대상과의 부호 있는 수평 거리. 추적 방향과 공격 사거리 계산에 사용한다.</summary>
        public float DeltaX => Root.position.x - _bodyCollider.transform.position.x;

        public GroundedMonsterTargetHandler(PlayerDetector detector, Collider2D bodyCollider, float maxHeightDifference)
            : base(detector)
        {
            _bodyCollider = bodyCollider;
            _maxHeightDifference = maxHeightDifference;
        }

        // 피벗과 몸통 높이가 달라도 발 위치를 비교할 수 있도록 Collider 하단을 사용한다.
        protected override bool CanTrackDetectedTarget() =>
            Mathf.Abs(PlayerCollider.bounds.min.y - _bodyCollider.bounds.min.y) <= _maxHeightDifference;
    }
}
