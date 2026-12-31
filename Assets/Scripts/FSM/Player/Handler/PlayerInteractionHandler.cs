namespace ProjectRE
{
    using UnityEngine;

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
            }
        }

        private void TryInteract()
        {
            if (Managers.Instance.Game.State != GameManager.GameState.Playing) return;
            // 쓰러진 뒤 리스폰을 기다리는 동안에는 상호작용하지 않는다.
            if (_health.IsDead.Value) return;
            // 탐지는 지형에 막히지 않으므로, 지붕이나 턱 아래에서 뛰어 위쪽 대상을 쓰지 못하게 땅에서만 받는다.
            if (!_groundDetector.IsGrounded) return;
            if (_nearbyTarget == null) return;
            _nearbyTarget.Interact();
        }

        private void OnDrawGizmosSelected()
        {
            Gizmos.color = Color.yellow;
            Gizmos.DrawWireSphere(transform.position, _interactRadius);
        }
    }
}
