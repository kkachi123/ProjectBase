namespace ProjectRE
{
    using UnityEngine;

    [RequireComponent(typeof(Rigidbody2D))]
    public class GroundedMotor2D : MonoBehaviour, IAgentMotor2D, IAgentMovementStop
    {
        private Rigidbody2D _rb;
        public float VerticalVelocity => _rb.linearVelocity.y;

        private void Awake()
        {
            _rb = GetComponent<Rigidbody2D>();
        }

        // 사망이나 비활성화 시 수직 속도를 유지한 채 수평 이동만 멈춘다.
        void IAgentMovementStop.Stop() => StopHorizontal();

        public void StopHorizontal()
        {
            _rb.linearVelocity = new Vector2(0f, _rb.linearVelocity.y);
        }

        public void Move(Vector2 horizontalInput, float moveSpeed)
        {
            Turn(horizontalInput);
            _rb.linearVelocityX = horizontalInput.x * moveSpeed;
        }

        private void Turn(Vector2 horizontalInput)
        {
            if (horizontalInput.x > 0) transform.localScale = new Vector3(1, 1, 1);
            else if (horizontalInput.x < 0) transform.localScale = new Vector3(-1, 1, 1);
        }

        public void Jump(float jumpForce)
        {
            // 점프 전 수직 속도를 초기화한다.
            _rb.linearVelocityY = 0f;
            _rb.AddForceY(jumpForce, ForceMode2D.Impulse);
        }

        /// <summary>중력 대신 정해진 속도로 내려간다.</summary>
        public void Descend(float speed) => _rb.linearVelocityY = -speed;

        /// <summary>높이를 유지한 채 보간 없이 바로 옮긴다.</summary>
        public void WarpToX(float x) => transform.position = new Vector3(x, transform.position.y, transform.position.z);

        public void Knockback(Vector3 horizontalInput, float knockForce)
        {
            // X축 속도를 초기화하고 넉백 힘을 적용
            _rb.linearVelocity = Vector2.zero;
            _rb.AddForce(horizontalInput * knockForce, ForceMode2D.Impulse);
        }
    }
}
