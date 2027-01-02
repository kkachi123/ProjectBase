namespace ProjectRE
{
    using UnityEngine;

    /// <summary>아래의 Player를 감지하면 예고 후 낙하하고 시작점으로 복귀한다.</summary>
    [RequireComponent(typeof(Rigidbody2D), typeof(BoxCollider2D), typeof(SpriteRenderer))]
    [RequireComponent(typeof(TrapContactDamage))]
    public sealed class SpikeHeadTrap : MonoBehaviour
    {
        private enum Phase { Waiting, Warning, Dropping, Returning, Cooldown }

        [SerializeField] private LayerMask _targetLayers;
        [SerializeField] private LayerMask _groundLayers;
        [SerializeField, Min(0.1f)] private float _detectionDistance = 8f;
        [SerializeField, Min(0.1f)] private float _detectionWidth = 2.5f;
        [SerializeField, Min(0.1f)] private float _warningDuration = 1f;
        [SerializeField, Min(0.1f)] private float _maxDropDistance = 8f;
        [SerializeField, Min(0.01f)] private float _dropSpeed = 12f;
        [SerializeField, Min(0.01f)] private float _returnSpeed = 2f;
        [SerializeField, Min(0f)] private float _cooldownDuration = 1f;
        [SerializeField] private Color _warningColor = new Color(1f, 0.3f, 0.3f, 1f);
        [SerializeField] private SoundCue _slamSound;
        [Tooltip("시작점으로 올라가는 동안 냅니다. 꺼 둔 채로 연결합니다.")]
        [SerializeField] private SustainedSoundEmitter _returnSound;

        private readonly Collider2D[] _detected = new Collider2D[8];
        private readonly RaycastHit2D[] _groundHits = new RaycastHit2D[1];
        private Rigidbody2D _body;
        private BoxCollider2D _damageCollider;
        private SpriteRenderer _spriteRenderer;
        private Vector2 _start;
        private Color _originalColor;
        private ContactFilter2D _detectionFilter;
        private ContactFilter2D _groundFilter;
        private Phase _phase;
        private float _remaining;

        private void Awake()
        {
            _body = GetComponent<Rigidbody2D>();
            _damageCollider = GetComponent<BoxCollider2D>();
            _spriteRenderer = GetComponent<SpriteRenderer>();
            _start = transform.position;
            _originalColor = _spriteRenderer.color;
            _detectionFilter = new ContactFilter2D { useLayerMask = true, layerMask = _targetLayers, useTriggers = false };
            _groundFilter = new ContactFilter2D { useLayerMask = true, layerMask = _groundLayers, useTriggers = false };
        }

        private void FixedUpdate()
        {
            switch (_phase)
            {
                case Phase.Waiting:
                    if (DetectPlayer())
                    {
                        _phase = Phase.Warning;
                        _remaining = _warningDuration;
                        _spriteRenderer.color = _warningColor;
                    }
                    break;
                case Phase.Warning:
                    _remaining -= Time.fixedDeltaTime;
                    if (_remaining <= 0f)
                    {
                        _spriteRenderer.color = _originalColor;
                        _phase = Phase.Dropping;
                    }
                    break;
                case Phase.Dropping:
                    if (Drop())
                    {
                        _phase = Phase.Returning;
                        Managers.Instance.Sound.PlayAt(_slamSound, _body.position);
                        _returnSound.enabled = true;
                    }
                    break;
                case Phase.Returning:
                    if (MoveTo(_start, _returnSpeed))
                    {
                        _phase = Phase.Cooldown;
                        _remaining = _cooldownDuration;
                        _returnSound.enabled = false;
                    }
                    break;
                case Phase.Cooldown:
                    _remaining -= Time.fixedDeltaTime;
                    if (_remaining <= 0f) _phase = Phase.Waiting;
                    break;
            }
        }

        private bool DetectPlayer()
        {
            Bounds bounds = _damageCollider.bounds;
            int groundCount = Physics2D.BoxCast(bounds.center, bounds.size, 0f, Vector2.down,
                _groundFilter, _groundHits, _detectionDistance);
            float depth = groundCount > 0 ? Mathf.Min(_detectionDistance, _groundHits[0].distance) : _detectionDistance;
            if (depth <= 0f) return false;
            Vector2 center = new Vector2(bounds.center.x, bounds.min.y - depth * 0.5f);
            int count = Physics2D.OverlapBox(center, new Vector2(_detectionWidth, depth), 0f, _detectionFilter, _detected);
            for (int i = 0; i < count; i++)
                if (_detected[i].GetComponentInParent<PlayerController>() != null) return true;
            return false;
        }

        private bool Drop()
        {
            const float skin = 0.01f;
            float remainingDistance = Mathf.Max(0f, _maxDropDistance - (_start.y - _body.position.y));
            float distance = Mathf.Min(_dropSpeed * Time.fixedDeltaTime, remainingDistance);
            if (distance <= 0f) return true;

            Bounds bounds = _damageCollider.bounds;
            int count = Physics2D.BoxCast(bounds.center, bounds.size, 0f, Vector2.down,
                _groundFilter, _groundHits, distance + skin);
            float move = count > 0 ? Mathf.Max(0f, _groundHits[0].distance - skin) : distance;
            _body.MovePosition(_body.position + Vector2.down * move);
            return count > 0 || distance >= remainingDistance;
        }

        private bool MoveTo(Vector2 target, float speed)
        {
            Vector2 next = Vector2.MoveTowards(_body.position, target, speed * Time.fixedDeltaTime);
            _body.MovePosition(next);
            return next == target;
        }
    }
}
