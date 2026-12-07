namespace ProjectRE
{
    using UnityEngine;

    /// <summary>직선 투사체 이동·충돌·소멸.</summary>
    [RequireComponent(typeof(Animator))]
    public class AgentProjectile2D : MonoBehaviour
    {
        private ProjectileDataSO _data;
        private Vector2 _direction;
        private Vector2 _origin;
        private LayerMask _targetMask;
        private float _damage;
        private float _remaining;
        private bool _active;
        private Animator _animator;
        private Collider2D _hitCollider;

        // 발사 설정과 소유자 없는 독립 수명 초기화.
        public void Initialize(ProjectileDataSO data, Vector2 direction, float damage, LayerMask targetMask, Vector2 origin)
        {
            _data = data;
            _direction = direction;
            _damage = damage;
            _targetMask = targetMask;
            _origin = origin;
            _remaining = data.Lifetime;
            _hitCollider = GetComponent<Collider2D>();
            if (_hitCollider is CircleCollider2D circle)
                circle.radius = data.Radius;
            _animator = GetComponent<Animator>();
            _active = true;
        }

        private void FixedUpdate()
        {
            if (!_active) return;
            float distance = _data.Speed * Mathf.Min(Time.fixedDeltaTime, _remaining);
            Vector2 start = transform.position;
            var hits = CastHits(start, distance);
            RaycastHit2D nearest = default;
            float nearestDistance = float.PositiveInfinity;
            foreach (var hit in hits)
            {
                if (hit.collider == null || hit.collider.transform.IsChildOf(transform)) continue;
                bool obstacle = (_data.ObstacleMask.value & (1 << hit.collider.gameObject.layer)) != 0;
                if (!obstacle && !hit.collider.TryGetComponent<IDamageable>(out _)) continue;
                if (hit.distance < nearestDistance) { nearest = hit; nearestDistance = hit.distance; }
            }
            if (nearest.collider != null)
            {
                transform.position = start + _direction * nearestDistance;
                if ((_targetMask.value & (1 << nearest.collider.gameObject.layer)) != 0 && nearest.collider.TryGetComponent<IDamageable>(out _))
                    AgentAttackHitUtility2D.Apply(nearest.collider, _damage, _origin);
                BeginDeath();
                return;
            }
            transform.position = start + _direction * distance;
            _remaining -= Time.fixedDeltaTime;
            if (_remaining <= 0f) BeginDeath();
        }

        private RaycastHit2D[] CastHits(Vector2 start, float distance)
        {
            int layers = _targetMask | _data.ObstacleMask;
            if (_hitCollider is BoxCollider2D box)
            {
                var (center, size, angle) = GetBoxCastPose(box, transform.localToWorldMatrix);
                return Physics2D.BoxCastAll(center, size, angle, _direction, distance, layers);
            }

            return Physics2D.CircleCastAll(start, _data.Radius, _direction, distance, layers);
        }

        // 장착 Prefab의 발사 자세와 비행 중 실제 자세에 같은 Collider 변환을 적용한다.
        internal static (Vector2 Center, Vector2 Size, float Angle) GetBoxCastPose(
            BoxCollider2D box, Matrix4x4 localToWorld)
        {
            Vector2 right = localToWorld.MultiplyVector(Vector3.right);
            Vector2 up = localToWorld.MultiplyVector(Vector3.up);
            Vector2 size = Vector2.Scale(box.size, new Vector2(right.magnitude, up.magnitude));
            float angle = Vector2.SignedAngle(Vector2.right, right);
            return (localToWorld.MultiplyPoint3x4(box.offset), size, angle);
        }

        private void BeginDeath()
        {
            _active = false;
            _hitCollider.enabled = false;
            _animator.SetBool("IsDissolving", true);
        }

        // 소멸 Clip 종료 Event.
        public void OnProjectileDeathFinished() => Destroy(gameObject);
    }
}
