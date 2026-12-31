namespace ProjectRE
{
    using UnityEngine;

    /// <summary>톱니를 초기 위치와 지정된 거리 사이에서 왕복시킨다.</summary>
    [RequireComponent(typeof(Rigidbody2D))]
    public sealed class SawPatrol : MonoBehaviour
    {
        [SerializeField, Min(0f)] private float _travelDistance = 3f;
        [SerializeField, Min(0.01f)] private float _speed = 2f;

        private Rigidbody2D _body;
        private Vector2 _start;
        private Vector2 _end;
        private bool _movingToEnd = true;

        private void Awake()
        {
            _body = GetComponent<Rigidbody2D>();
            _start = transform.position;
            _end = _start + Vector2.right * _travelDistance;
        }

        private void FixedUpdate()
        {
            Vector2 target = _movingToEnd ? _end : _start;
            Vector2 next = Vector2.MoveTowards(_body.position, target, _speed * Time.fixedDeltaTime);
            _body.MovePosition(next);
            if (next == target) _movingToEnd = !_movingToEnd;
        }
    }
}
