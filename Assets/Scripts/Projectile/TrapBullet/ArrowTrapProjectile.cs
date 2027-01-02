namespace ProjectRE
{
    using UnityEngine;

    /// <summary>화살의 이동, 충돌 피해와 수명을 관리한다.</summary>
    [RequireComponent(typeof(Rigidbody2D), typeof(Collider2D))]
    public sealed class ArrowTrapProjectile : MonoBehaviour
    {
        [SerializeField] private LayerMask _targetLayers;
        [SerializeField] private LayerMask _terrainLayers;
        [Tooltip("벽이나 바닥에 박힐 때 냅니다. 대상이 맞을 때는 맞은 쪽의 피격음만 납니다.")]
        [SerializeField] private SoundCue _terrainHitSound;

        private ArrowTrapLauncher _owner;
        private Rigidbody2D _body;
        private float _damage;
        private float _remainingLifetime;
        private bool _launched;

        private void Awake() => _body = GetComponent<Rigidbody2D>();

        public void Launch(ArrowTrapLauncher launcher, Vector2 direction, float speed, float damageAmount, float lifetime)
        {
            _owner = launcher;
            _damage = damageAmount;
            _remainingLifetime = lifetime;
            _launched = true;
            _body.linearVelocity = direction.normalized * speed;
        }

        private void Update()
        {
            if (!_launched) return;
            _remainingLifetime -= Time.deltaTime;
            if (_remainingLifetime <= 0f) ReturnToPool();
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            if (!_launched) return;

            int layer = 1 << other.gameObject.layer;
            if ((_targetLayers.value & layer) != 0)
            {
                IDamageable target = other.GetComponentInParent<IDamageable>();
                if (target != null)
                {
                    target.TakeDamage(_damage);
                    ReturnToPool();
                }
            }
            else if (!other.isTrigger && (_terrainLayers.value & layer) != 0)
            {
                Managers.Instance.Sound.PlayAt(_terrainHitSound, _body.position);
                ReturnToPool();
            }
        }

        private void ReturnToPool()
        {
            if (!_launched) return;
            _owner.Return(this);
        }

        internal void ResetForPool()
        {
            _launched = false;
            _body.linearVelocity = Vector2.zero;
            _owner = null;
        }
    }
}
