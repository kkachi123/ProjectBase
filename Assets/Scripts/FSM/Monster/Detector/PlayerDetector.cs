namespace ProjectRE
{
    using UnityEngine;

    /// <summary>지상·비행 몬스터가 공유하는 Player 감지 반경과 장애물 시야 검사.</summary>
    public class PlayerDetector : MonoBehaviour
    {
        [Header("플레이어 감지")]
        [Tooltip("감지 원점에서 플레이어 몸통 중심까지의 시야를 가리는 레이어입니다.")]
        [SerializeField] private LayerMask _obstacleMask;
        [Tooltip("몬스터 위치에 더하는 월드 좌표 기준 감지 원점 오프셋입니다.")]
        [SerializeField] private Vector3 _offset = new Vector3(0f, 1.0f, 0f);
        [Tooltip("감지 원점에서 플레이어 몸통 중심까지 허용하는 최대 거리입니다.")]
        [Range(0, 20)]
        [SerializeField] private float _viewRadius = 5f;

        /// <summary>감지 반경 안의 대상만 시야 검사.</summary>
        public bool CanDetect(Collider2D target)
        {
            Vector2 origin = transform.position + _offset;
            Vector2 center = target.bounds.center;
            return (center - origin).sqrMagnitude <= _viewRadius * _viewRadius
                && !Physics2D.Linecast(origin, center, _obstacleMask);
        }

        /// <summary>탐색 원점과 반경 표시.</summary>
        private void OnDrawGizmos()
        {
            Gizmos.color = Color.red;
            Gizmos.DrawWireSphere(transform.position + _offset, _viewRadius);
        }
    }
}
