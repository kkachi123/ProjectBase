namespace ProjectRE
{
    using UnityEngine;
    using System;

    /// <summary>
    /// BoxCast 기반 지면 접촉 여부 갱신 및 상태 변화 이벤트 발행.
    /// </summary>
    public class GroundDetector : MonoBehaviour
    {
        [Header("접지 검사")]
        [Tooltip("지상 상태로 판정할 바닥 Collider2D 레이어입니다.")]
        [SerializeField] private LayerMask _groundLayers;
        [Tooltip("발밑을 검사하는 BoxCast의 가로·세로 크기입니다.")]
        [SerializeField] private Vector2 _rayBoxSize = new Vector2(0.5f, 0.1f);
        [Tooltip("캐릭터 위치에서 빼서 BoxCast 시작점을 정하는 월드 오프셋입니다. Y가 양수면 아래에서 시작합니다.")]
        [SerializeField] private Vector3 _playerFootPos = new Vector3(0f, 0.6f, 0f);

        /// <summary>마지막 지면 감지 결과.</summary>
        public bool IsGrounded { get; private set; }

        /// <summary>마지막으로 밟은 바닥. 공중에 있는 동안에도 유지한다.</summary>
        public Collider2D GroundCollider { get; private set; }

        /// <summary>마지막으로 밟은 바닥의 접촉 위치.</summary>
        public Vector2 GroundPoint { get; private set; }

        /// <summary>지면 접촉 상태 변경 시 새 상태 전달.</summary>
        public event Action<bool> OnGroundedChanged;

        /// <summary>현재 위치의 지면 감지 및 상태 변경 통지.</summary>
        public void UpdateGroundedStatus()
        {
            RaycastHit2D hit = Physics2D.BoxCast(transform.position - _playerFootPos, _rayBoxSize, 0f, Vector2.down, 0.1f, _groundLayers);
            bool nextIsGrounded = hit.collider != null;
            if (nextIsGrounded)
            {
                GroundCollider = hit.collider;
                GroundPoint = hit.point;
            }

            if (nextIsGrounded != IsGrounded)
            {
                IsGrounded = nextIsGrounded;
                OnGroundedChanged?.Invoke(IsGrounded);
            }
        }

        private void OnDrawGizmos()
        {
            // 실제 접지 검사에 사용하는 BoxCast의 시작점과 끝점.
            Vector3 startPos = transform.position - _playerFootPos;
            Vector3 endPos = startPos + Vector3.down * 0.1f;

            Gizmos.DrawWireCube(startPos, new Vector3(_rayBoxSize.x, _rayBoxSize.y, 0.1f));

            Gizmos.DrawLine(startPos, endPos);
            // 땅에 닿아 있으면 초록색, 아니면 빨간색으로 그린다.
            Gizmos.color = Color.red;
            if (IsGrounded) Gizmos.color = Color.green;

            Gizmos.DrawWireCube(endPos, new Vector3(_rayBoxSize.x, _rayBoxSize.y, 0.1f));
        }
    }
}
