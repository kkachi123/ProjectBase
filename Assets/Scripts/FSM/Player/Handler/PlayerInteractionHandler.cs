namespace ProjectRE
{
    using UnityEngine;

    /// <summary>가까운 상호작용 대상을 찾아, 지금 쓸 수 있는 대상을 알려 주고 입력을 받으면 실행한다.</summary>
    public class PlayerInteractionHandler : MonoBehaviour
    {
        [SerializeField] private float _interactRadius = 2f;
        [SerializeField] private LayerMask _interactLayer;

        private PlayerInput _playerInput;
        private Health _health;
        private GroundDetector _groundDetector;

        private readonly Collider2D[] _hitBuffer = new Collider2D[8];
        private ContactFilter2D _contactFilter;
        private IInteractable _nearbyTarget;

        /// <summary>지금 입력하면 실행할 대상. 없거나 쓸 수 없는 상태면 null이다.</summary>
        public IInteractable AvailableTarget => CanInteract() ? _nearbyTarget : null;

        /// <summary>`AvailableTarget`의 상호작용 영역.</summary>
        public Bounds TargetBounds { get; private set; }

        private void Awake()
        {
            _playerInput = GetComponent<PlayerInput>();
            _health = GetComponent<Health>();
            _groundDetector = GetComponent<GroundDetector>();

            _contactFilter = new ContactFilter2D();
            _contactFilter.SetLayerMask(_interactLayer);
            _contactFilter.useTriggers = true;

        }

        private void OnEnable()
        {
            _playerInput.OnInteractRequested += TryInteract;
        }

        private void OnDisable()
        {
            _playerInput.OnInteractRequested -= TryInteract;
        }

        private void Update() => DetectNearbyTarget();

        private void DetectNearbyTarget()
        {
            int count = Physics2D.OverlapCircle(transform.position, _interactRadius, _contactFilter, _hitBuffer);
            _nearbyTarget = null;

            float minDist = float.MaxValue;
            for (int i = 0; i < count; i++)
            {
                if (!_hitBuffer[i].TryGetComponent(out IInteractable interactable)) continue;
                float dist = Vector2.SqrMagnitude(_hitBuffer[i].transform.position - transform.position);
                if (dist >= minDist) continue;
                minDist = dist;
                _nearbyTarget = interactable;
                TargetBounds = _hitBuffer[i].bounds;
            }
        }

        private void TryInteract()
        {
            if (CanInteract()) _nearbyTarget.Interact();
        }

        // 쓰러진 뒤 리스폰을 기다리는 동안에는 상호작용하지 않는다.
        // 탐지는 지형에 막히지 않으므로, 지붕이나 턱 아래에서 뛰어 위쪽 대상을 쓰지 못하게 땅에서만 받는다.
        private bool CanInteract() =>
            _nearbyTarget != null
            && !_playerInput.IsInputBlocked
            && Managers.Instance.Game.State == GameManager.GameState.Playing
            && !_health.IsDead.Value
            && _groundDetector.IsGrounded;

        private void OnDrawGizmosSelected()
        {
            Gizmos.color = Color.yellow;
            Gizmos.DrawWireSphere(transform.position, _interactRadius);
        }
    }
}
