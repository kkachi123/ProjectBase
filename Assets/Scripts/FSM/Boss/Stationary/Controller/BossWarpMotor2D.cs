namespace ProjectRE
{
    using UnityEngine;

    /// <summary>걷지 않는 보스의 몸을 움직이고 멈춘다.</summary>
    [RequireComponent(typeof(Rigidbody2D))]
    public sealed class BossWarpMotor2D : MonoBehaviour, IAgentMovementStop
    {
        private Rigidbody2D _body;

        private void Awake() => _body = GetComponent<Rigidbody2D>();

        public void Stop() => _body.linearVelocity = Vector2.zero;

        // 그림과 판정을 함께 뒤집는다.
        public void Face(float direction) => transform.localScale = new Vector3(Mathf.Sign(direction), 1f, 1f);
    }
}
