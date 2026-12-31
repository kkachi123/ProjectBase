namespace ProjectRE
{
    using UnityEngine;

    /// <summary>몸통 앞쪽 끝 바로 앞에 디딜 바닥이 있는지 감지.</summary>
    [RequireComponent(typeof(Collider2D))]
    public class LedgeDetector : MonoBehaviour
    {
        // 바닥 표면에서 시작하면 놓칠 수 있어 발밑보다 조금 위에서 검사한다.
        private const float StartHeight = 0.1f;

        [Tooltip("디딜 수 있는 바닥으로 판정할 레이어입니다.")]
        [SerializeField] private LayerMask _groundLayers;
        [Tooltip("몸통 Collider 앞쪽 끝에서 바닥을 검사할 지점까지의 수평 거리입니다.")]
        [SerializeField] private float _checkDistance = 0.2f;
        [Tooltip("내려가도 되는 최대 높이입니다. 바닥이 이보다 낮으면 낭떠러지로 봅니다.")]
        [SerializeField] private float _maxStepDown = 0.5f;

        private Collider2D _bodyCollider;

        private void Awake() => _bodyCollider = GetComponent<Collider2D>();

        /// <summary>해당 방향 앞에 디딜 바닥이 있는지 확인. direction은 오른쪽 양수, 왼쪽 음수.</summary>
        public bool HasGroundAhead(float direction) =>
            Physics2D.Raycast(GetCheckPoint(_bodyCollider.bounds, direction), Vector2.down, StartHeight + _maxStepDown, _groundLayers);

        private Vector2 GetCheckPoint(Bounds body, float direction) =>
            new(body.center.x + Mathf.Sign(direction) * (body.extents.x + _checkDistance), body.min.y + StartHeight);

        /// <summary>바라보는 방향의 검사선 표시.</summary>
        private void OnDrawGizmos()
        {
            Vector3 start = GetCheckPoint(GetComponent<Collider2D>().bounds, transform.localScale.x);
            Gizmos.color = Color.yellow;
            Gizmos.DrawLine(start, start + Vector3.down * (StartHeight + _maxStepDown));
        }
    }
}
