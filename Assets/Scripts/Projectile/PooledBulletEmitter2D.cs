namespace ProjectRE
{
    using System;
    using System.Collections.Generic;
    using UnityEngine;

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

    /// <summary>씬 풀에서 빌린 탄환을 반원 배치로 펼친 뒤 지정된 간격으로 대상에게 발사한다.</summary>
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

        [Header("탄환 배치")]
        [SerializeField, Tooltip("준비탄이 붙어 함께 움직이고 뒤집히는 기준 Transform입니다.")]
        private Transform _formationRoot;
        [SerializeField] private Transform _firstSpawnPoint;
        [SerializeField] private Transform _lastSpawnPoint;

        private readonly List<PreparedShot> _prepared = new();
        private BulletFormation2D _formation;
        private SceneProjectilePool _pool;
        private BulletVolleySettings _settings;
        private Func<Vector2?> _getTargetPosition;
        private float _projectileRadius;
        private float _spreadStartedAt;
        private float _nextActionAt;
        private int _projectileCount;
        private int _nextShot;
        private int _remainingVolleys;

        private void Awake() => _formation = new BulletFormation2D(_formationRoot, _firstSpawnPoint, _lastSpawnPoint);

        /// <summary>연사를 시작한다. 대상 위치가 null이 되면 남은 준비탄을 풀로 돌려보내고 중단한다.</summary>
        internal void Begin(BulletVolleySettings settings, int projectileCount, int repetitions,
            Func<Vector2?> getTargetPosition)
        {
            if (_remainingVolleys > 0)
                return;

            var prefab = settings.Projectile.Prefab.GetComponent<PooledProjectile2D>();
            _pool = SceneProjectilePool.GetOrCreate(gameObject.scene, prefab);
            _projectileRadius = GetWorldRadius(prefab);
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

        // 연사를 시작하기 전에도 비활성화될 수 있어 풀이 없으면 돌려보낼 탄환도 없다.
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

        // 준비탄은 기준 Transform의 자식으로 붙으므로 기준과 프리팹의 스케일을 함께 반영한다.
        private float GetWorldRadius(PooledProjectile2D prefab)
        {
            Vector3 scale = Vector3.Scale(_formationRoot.lossyScale, prefab.transform.localScale);
            return prefab.GetComponent<CircleCollider2D>().radius * Mathf.Max(Mathf.Abs(scale.x), Mathf.Abs(scale.y));
        }

        private void PrepareVolley(float now)
        {
            _nextShot = 0;
            _spreadStartedAt = now;
            _nextActionAt = now + _settings.SpreadDuration;

            for (int i = 0; i < _projectileCount; i++)
            {
                var (start, end) = _formation.GetSlot(i, _projectileCount, _settings.ArcHeight, _projectileRadius,
                    _settings.Projectile.ObstacleMask);
                var projectile = _pool.Rent();
                projectile.transform.SetParent(_formationRoot, false);
                projectile.transform.SetLocalPositionAndRotation(start, Quaternion.identity);
                projectile.PrepareHeld();
                _prepared.Add(new PreparedShot(projectile, start, end));
            }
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
                direction = _formationRoot.TransformVector(Vector3.right);
            direction.Normalize();
            float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
            projectile.transform.SetParent(_pool.transform, false);
            projectile.transform.SetPositionAndRotation(start, Quaternion.Euler(0f, 0f, angle));
            projectile.Initialize(_settings.Projectile, direction, _settings.Damage, _settings.TargetMask, start);
        }
    }
}
