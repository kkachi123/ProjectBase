namespace ProjectRE
{
    using System;
    using UnityEngine;

    /// <summary>Player가 밟으면 예고 후 낙하하고 시작 위치가 비었을 때 복구한다. 보이고 들리는 연출은 이벤트를 받는 쪽이 맡는다.</summary>
    [RequireComponent(typeof(Rigidbody2D), typeof(BoxCollider2D))]
    public sealed class FallingPlatform : MonoBehaviour
    {
        private enum Phase { Ready, Warning, Falling, WaitingToRestore }

        [SerializeField, Min(0f)] private float _warningDuration = 0.5f;
        [SerializeField, Min(0.1f)] private float _fallAcceleration = 15f;
        [SerializeField, Min(0.01f)] private float _maxFallSpeed = 12f;
        [SerializeField, Min(0.1f)] private float _fallDistance = 4f;
        [SerializeField, Min(0f)] private float _restoreDelay = 3f;
        [SerializeField] private LayerMask _playerLayers;
        [SerializeField] private LayerMask _groundLayers;

        private readonly RaycastHit2D[] _groundHits = new RaycastHit2D[4];
        private readonly Collider2D[] _occupants = new Collider2D[8];
        private Rigidbody2D _body;
        private BoxCollider2D _platform;
        private Vector2 _origin;
        private ContactFilter2D _groundFilter;
        private ContactFilter2D _playerFilter;
        private Phase _phase;
        private float _remaining;
        private float _currentFallSpeed;

        public float WarningDuration => _warningDuration;

        /// <summary>밟혀서 예고가 시작될 때 알린다.</summary>
        public event Action WarningStarted;
        /// <summary>떨어지기 시작할 때 알린다.</summary>
        public event Action FallStarted;
        /// <summary>다 떨어져 밟을 수 없게 될 때 알린다.</summary>
        public event Action Vanished;
        /// <summary>시작 위치로 돌아와 다시 밟을 수 있을 때 알린다.</summary>
        public event Action Restored;

        private void Awake()
        {
            _body = GetComponent<Rigidbody2D>();
            _platform = GetComponent<BoxCollider2D>();
            _origin = transform.position;
            _groundFilter = new ContactFilter2D { useLayerMask = true, layerMask = _groundLayers, useTriggers = false };
            _playerFilter = new ContactFilter2D { useLayerMask = true, layerMask = _playerLayers, useTriggers = false };
        }

        private void OnCollisionEnter2D(Collision2D collision)
        {
            if (_phase != Phase.Ready || collision.collider.GetComponentInParent<PlayerController>() == null) return;
            if (collision.collider.bounds.min.y < _platform.bounds.max.y - 0.1f) return;
            _phase = Phase.Warning;
            _remaining = _warningDuration;
            WarningStarted?.Invoke();
        }

        private void FixedUpdate()
        {
            switch (_phase)
            {
                case Phase.Warning:
                    _remaining -= Time.fixedDeltaTime;
                    if (_remaining <= 0f) StartFall();
                    break;
                case Phase.Falling:
                    Fall();
                    break;
                case Phase.WaitingToRestore:
                    _remaining -= Time.fixedDeltaTime;
                    if (_remaining <= 0f && OriginIsFree()) Restore();
                    break;
            }
        }

        private void StartFall()
        {
            _currentFallSpeed = 0f;
            _phase = Phase.Falling;
            FallStarted?.Invoke();
        }

        private void Fall()
        {
            const float skin = 0.02f;
            _currentFallSpeed = Mathf.Min(_currentFallSpeed + _fallAcceleration * Time.fixedDeltaTime, _maxFallSpeed);
            float distance = Mathf.Min(_currentFallSpeed * Time.fixedDeltaTime, _fallDistance - (_origin.y - _body.position.y));
            if (distance <= 0f) { Hide(); return; }
            int count = _platform.Cast(Vector2.down, _groundFilter, _groundHits, distance + skin);
            float move = count > 0 ? Mathf.Max(0f, _groundHits[0].distance - skin) : distance;
            _body.MovePosition(_body.position + Vector2.down * move);
            if (count > 0 || _origin.y - _body.position.y + move >= _fallDistance) Hide();
        }

        private void Hide()
        {
            _platform.enabled = false;
            _remaining = _restoreDelay;
            _phase = Phase.WaitingToRestore;
            Vanished?.Invoke();
        }

        private bool OriginIsFree()
        {
            Vector2 center = _origin + Vector2.Scale(_platform.offset, transform.lossyScale);
            Vector2 size = Vector2.Scale(_platform.size, transform.lossyScale);
            int count = Physics2D.OverlapBox(center, size, 0f, _playerFilter, _occupants);
            for (int i = 0; i < count; i++)
                if (_occupants[i].GetComponentInParent<PlayerController>() != null) return false;
            return true;
        }

        private void Restore()
        {
            _body.position = _origin;
            _platform.enabled = true;
            _phase = Phase.Ready;
            Restored?.Invoke();
        }
    }
}
