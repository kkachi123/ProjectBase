namespace ProjectRE
{
    using UnityEngine;

    /// <summary>걷지 않는 보스의 몸을 정한 자리로 옮기고 바닥까지 내린다.</summary>
    [RequireComponent(typeof(Rigidbody2D))]
    public sealed class BossWarpMotor2D : MonoBehaviour, IAgentMovementStop
    {
        private Rigidbody2D _body;

        /// <summary>보스가 서 있는 바닥 높이. 맵에 놓인 자리를 기준으로 한다.</summary>
        public float FloorY { get; private set; }

        // 물리로 내려온 높이에는 계산 오차가 조금 남는다.
        public bool IsOnFloor => transform.position.y - FloorY < 0.01f;

        private void Awake()
        {
            _body = GetComponent<Rigidbody2D>();
            FloorY = transform.position.y;
        }

        public void Stop() => _body.linearVelocity = Vector2.zero;

        // 그림과 판정을 함께 뒤집는다.
        public void Face(float direction) => transform.localScale = new Vector3(Mathf.Sign(direction), 1f, 1f);

        // 사라져 있는 동안에는 몸통 판정을 꺼서 맞지 않게 한다.
        public void SetPresent(bool value) => _body.simulated = value;

        // 보간 없이 바로 옮긴다.
        public void WarpTo(Vector2 position) => transform.position = position;

        /// <summary>물리 스텝마다 호출하면 정한 속도로 내려간다. 이번 스텝에 바닥에 닿으면 true.</summary>
        public bool Descend(float speed)
        {
            float y = Mathf.Max(_body.position.y - speed * Time.fixedDeltaTime, FloorY);
            _body.MovePosition(new Vector2(_body.position.x, y));
            return y <= FloorY;
        }
    }
}
