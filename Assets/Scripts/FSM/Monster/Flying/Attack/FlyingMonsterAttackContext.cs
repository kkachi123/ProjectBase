namespace ProjectRE
{
    using System.Collections.Generic;
    using UnityEngine;

    /// <summary>비행 공격 실행 참조와 돌진 경로 검사.</summary>
    public class FlyingMonsterAttackContext
    {
        public readonly Transform Owner;
        public readonly Rigidbody2D Body;
        public readonly Collider2D Collider;
        public readonly FlyingMotor2D Motor;
        public readonly FlyingMovementHandler2D Movement;
        public readonly FlyingMonsterAnimator Animator;
        public readonly AttackRangeIndicator2D Indicator;
        public readonly LayerMask TargetMask;
        public readonly LayerMask ObstacleMask;
        public Collider2D Target { get; set; }
        private readonly ContactFilter2D _wallFilter;
        private readonly List<RaycastHit2D> _wallHits = new();
        private Collider2D _ignoredTarget;
        private bool _previousIgnore;

        public FlyingMonsterAttackContext(Transform owner, FlyingMotor2D motor, FlyingMovementHandler2D movement,
            FlyingMonsterAnimator animator, AttackRangeIndicator2D indicator, LayerMask targetMask, LayerMask obstacleMask)
        {
            Owner = owner;
            Body = owner.GetComponent<Rigidbody2D>();
            Collider = owner.GetComponent<Collider2D>();
            Motor = motor;
            Movement = movement;
            Animator = animator;
            Indicator = indicator;
            TargetMask = targetMask;
            ObstacleMask = obstacleMask;
            _wallFilter = new ContactFilter2D();
            _wallFilter.SetLayerMask(obstacleMask);
            _wallFilter.useTriggers = false;
        }

        // 몸통 이동 경로의 첫 벽까지 거리.
        public float WallDistance(Vector2 direction, float distance)
        {
            int count = Collider.Cast(direction, _wallFilter, _wallHits, distance);
            float result = distance;
            for (int i = 0; i < count; i++)
            {
                RaycastHit2D hit = _wallHits[i];
                if (Vector2.Dot(hit.normal, direction) < -0.01f)
                    result = Mathf.Min(result, hit.distance);
            }
            return result;
        }

        // 돌진 피해 범위의 첫 유효 대상.
        public RaycastHit2D FindTarget(Vector2 direction, float distance, float radius)
        {
            var hits = Physics2D.CircleCastAll(Collider.bounds.center, radius, direction, distance, TargetMask);
            RaycastHit2D first = default;
            float nearest = float.PositiveInfinity;
            foreach (var hit in hits)
            {
                if (hit.collider == null || hit.collider.transform.IsChildOf(Owner)) continue;
                if (!hit.collider.TryGetComponent<IDamageable>(out _)) continue;
                if (hit.distance < nearest) { first = hit; nearest = hit.distance; }
            }
            return first;
        }

        public void Move(Vector2 direction, float distance) => Body.MovePosition(Body.position + direction * distance);

        // 대상과의 몸통 충돌은 돌진 타격 검사를 방해하지 않도록 임시 해제.
        public void IgnoreTargetCollision(Collider2D target)
        {
            if (target == null || !target.enabled || !target.gameObject.activeInHierarchy) return;
            _ignoredTarget = target;
            _previousIgnore = Physics2D.GetIgnoreCollision(Collider, target);
            Physics2D.IgnoreCollision(Collider, target, true);
        }

        public void RestoreTargetCollision()
        {
            if (_ignoredTarget != null && _ignoredTarget.enabled && _ignoredTarget.gameObject.activeInHierarchy)
                Physics2D.IgnoreCollision(Collider, _ignoredTarget, _previousIgnore);
            _ignoredTarget = null;
        }
    }
}
