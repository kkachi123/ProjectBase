namespace ProjectRE
{
    using UnityEngine;

    /// <summary>가시 공을 시작 위치 위의 고정점을 중심으로 왕복시킨다.</summary>
    [RequireComponent(typeof(Rigidbody2D))]
    public sealed class SpikedBallSwing : MonoBehaviour
    {
        [SerializeField, Min(0.1f)] private float _radius = 2.5f;
        [SerializeField, Range(0f, 89f)] private float _swingAngle = 70f;
        [SerializeField, Min(0.1f)] private float _swingPeriod = 4f;
        [SerializeField] private Transform _chain;

        private Rigidbody2D _body;
        private Vector2 _center;
        private float _elapsed;

        private void Awake()
        {
            _body = GetComponent<Rigidbody2D>();
            _center = (Vector2)transform.position + Vector2.up * _radius;
            SpriteRenderer chainRenderer = _chain.GetComponent<SpriteRenderer>();
            chainRenderer.size = new Vector2(chainRenderer.size.x, _radius);
        }

        private void FixedUpdate()
        {
            _elapsed = Mathf.Repeat(_elapsed + Time.fixedDeltaTime, _swingPeriod);
            float radians = _swingAngle * Mathf.Sin(_elapsed * 2f * Mathf.PI / _swingPeriod) * Mathf.Deg2Rad;
            Vector2 next = _center + new Vector2(Mathf.Sin(radians), -Mathf.Cos(radians)) * _radius;
            _body.MovePosition(next);
        }

        private void LateUpdate() => UpdateChain(_body.position);

        private void UpdateChain(Vector2 ballPosition)
        {
            Vector2 direction = _center - ballPosition;
            _chain.position = (Vector3)(ballPosition + direction * 0.5f);
            _chain.rotation = Quaternion.FromToRotation(Vector3.up, direction);
        }
    }
}
