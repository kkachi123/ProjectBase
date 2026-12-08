namespace ProjectRE
{
    using System;
    using System.Collections.Generic;
    using UnityEngine;
    using UnityEngine.Serialization;

    [Serializable]
    internal struct BulletVolleySettings
    {
        public ProjectileDataSO Projectile;
        public LayerMask TargetMask;
        [Min(0f)] public float Damage;
        [Min(0f)] public float ArcHeight;
        [Min(0.01f)] public float SpreadDuration;
        [Min(0f)] public float ShotInterval;
        [Min(0f)] public float VolleyInterval;
    }

    /// <summary>씬 풀에서 탄환을 대여해 반원으로 배치하고 지정된 간격으로 발사한다.</summary>
    [DisallowMultipleComponent]
    public sealed class PooledBulletEmitter2D : MonoBehaviour
    {
        private readonly struct PreparedShot
        {
            public readonly PooledProjectile2D Projectile;
            public readonly Vector3 Start;
            public readonly Vector3 End;

            public PreparedShot(PooledProjectile2D projectile, Vector3 start, Vector3 end)
            {
                Projectile = projectile;
                Start = start;
                End = end;
            }
        }

        [Header("탄환 배치 기준점")]
        [FormerlySerializedAs("_firstShoulder"), SerializeField] private Transform _firstSpawnPoint;
        [FormerlySerializedAs("_lastShoulder"), SerializeField] private Transform _lastSpawnPoint;

        private readonly List<PreparedShot> _prepared = new();
        private Transform _formation;
        private SceneProjectilePool _pool;
        private BulletVolleySettings _settings;
        private Func<Vector2?> _getTargetPosition;
        private float _projectileRadius;
        private float _spreadStartedAt;
        private float _nextActionAt;
        private int _projectileCount;
        private int _nextShot;
        private int _remainingVolleys;

        internal void Begin(BulletVolleySettings settings, int projectileCount, int repetitions,
            Func<Vector2?> getTargetPosition)
        {
            if (!isActiveAndEnabled || _remainingVolleys > 0)
                return;

            var prefab = settings.Projectile.Prefab.GetComponent<PooledProjectile2D>();
            _pool = SceneProjectilePool.GetOrCreate(gameObject.scene, prefab);
            _formation = _firstSpawnPoint.parent;
            _projectileRadius = prefab.GetComponent<CircleCollider2D>().radius;
            _settings = settings;
            _getTargetPosition = getTargetPosition;
            _projectileCount = projectileCount;
            _remainingVolleys = repetitions;
            PrepareVolley(Time.time);
        }

        private void Update()
        {
            if (_remainingVolleys == 0)
                return;

            if (_getTargetPosition() is not Vector2 targetPosition)
            {
                CancelPrepared();
                return;
            }

            float now = Time.time;
            if (_prepared.Count == 0)
            {
                if (now >= _nextActionAt)
                    PrepareVolley(now);
                return;
            }

            if (_nextShot == 0)
                SpreadPrepared(now);
            if (now < _nextActionAt)
                return;

            Launch(_prepared[_nextShot++].Projectile, targetPosition);
            if (_nextShot < _prepared.Count)
            {
                _nextActionAt = now + _settings.ShotInterval;
                return;
            }

            _prepared.Clear();
            _remainingVolleys--;
            _nextActionAt = now + _settings.VolleyInterval;
            if (_remainingVolleys == 0)
                _getTargetPosition = null;
        }

        private void OnDisable() => CancelPrepared();

        private void CancelPrepared()
        {
            if (_pool != null)
            {
                for (int i = _nextShot; i < _prepared.Count; i++)
                    _pool.Return(_prepared[i].Projectile);
            }

            _prepared.Clear();
            _remainingVolleys = 0;
            _getTargetPosition = null;
        }

        private void PrepareVolley(float now)
        {
            _nextShot = 0;
            _spreadStartedAt = now;
            _nextActionAt = now + _settings.SpreadDuration;
            Vector3 first = _firstSpawnPoint.localPosition;
            Vector3 last = _formation.InverseTransformPoint(_lastSpawnPoint.position);

            for (int i = 0; i < _projectileCount; i++)
            {
                float step = _projectileCount == 1 ? 0.5f : (float)i / (_projectileCount - 1);
                float angle = Mathf.PI * step;
                float across = (1f - Mathf.Cos(angle)) * 0.5f;
                Vector3 end = Vector3.Lerp(first, last, across) + Vector3.up * (Mathf.Sin(angle) * _settings.ArcHeight);
                Vector3 start = KeepInsideWall(step <= 0.5f ? first : last);
                end = KeepInsideWall(end);

                var projectile = _pool.Rent();
                projectile.transform.SetParent(_formation, false);
                projectile.transform.SetLocalPositionAndRotation(start, Quaternion.identity);
                projectile.gameObject.SetActive(true);
                var animator = projectile.GetComponent<Animator>();
                animator.SetBool("IsDissolving", false);
                animator.Play("Flight", 0, 0f);
                animator.Update(0f);
                _prepared.Add(new PreparedShot(projectile, start, end));
            }
        }

        // 슬롯과 몸통 중심 사이에 지형이 있으면 탄환의 외곽이 벽 앞에 남도록 제한한다.
        private Vector3 KeepInsideWall(Vector3 localPoint)
        {
            Vector3 worldPoint = _formation.TransformPoint(localPoint);
            float centerX = _formation.position.x;
            float deltaX = worldPoint.x - centerX;
            Vector2 direction = Vector2.right * Mathf.Sign(deltaX);
            var hit = Physics2D.CircleCast(new Vector2(centerX, worldPoint.y), _projectileRadius,
                direction, Mathf.Abs(deltaX), _settings.Projectile.ObstacleMask);
            if (hit.collider != null)
                worldPoint.x = centerX + direction.x * Mathf.Max(0f, hit.distance - 0.01f);
            return _formation.InverseTransformPoint(worldPoint);
        }

        private void SpreadPrepared(float now)
        {
            float progress = Mathf.Clamp01((now - _spreadStartedAt) / _settings.SpreadDuration);
            foreach (var shot in _prepared)
                shot.Projectile.transform.localPosition = Vector3.Lerp(shot.Start, shot.End, progress);
        }

        private void Launch(PooledProjectile2D projectile, Vector2 targetPosition)
        {
            Vector3 start = projectile.transform.position;
            Vector2 direction = targetPosition - (Vector2)start;
            if (direction == Vector2.zero)
                direction = _formation.TransformVector(Vector3.right);
            direction.Normalize();
            float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
            projectile.transform.SetParent(_pool.transform, false);
            projectile.transform.SetPositionAndRotation(start, Quaternion.Euler(0f, 0f, angle));
            projectile.Initialize(_settings.Projectile, direction, _settings.Damage, _settings.TargetMask, start);
        }
    }
}
