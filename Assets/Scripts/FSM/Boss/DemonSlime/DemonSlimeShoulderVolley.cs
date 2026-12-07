namespace ProjectRE
{
    using System;
    using System.Collections.Generic;
    using UnityEngine;

    /// <summary>착지 때 선택한 체력 구간으로 준비탄 배치와 회복 중 순차 발사를 실행한다.</summary>
    [DisallowMultipleComponent]
    public sealed class DemonSlimeShoulderVolley : MonoBehaviour, IBossRecoveryAction
    {
        [Serializable]
        private struct HealthBand
        {
            [Range(0f, 100f)] public float MaxHealthPercent;
            [Min(1)] public int ProjectileCount;
            [Min(1)] public int Repetitions;
        }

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

        [Header("어깨 탄환")]
        [SerializeField] private ProjectileDataSO _projectile;
        [SerializeField] private LayerMask _targetMask;
        [SerializeField, Min(0f)] private float _damage = 1f;
        [SerializeField] private Transform _firstShoulder;
        [SerializeField] private Transform _lastShoulder;
        [SerializeField, Min(0f)] private float _arcHeight = 0.9f;

        [Header("발사 시간 · 초")]
        [SerializeField, Min(0.01f)] private float _spreadDuration = 0.2f;
        [SerializeField, Min(0f)] private float _shotInterval = 0.12f;
        [SerializeField, Min(0f)] private float _volleyInterval = 0.2f;
        [Tooltip("목록 크기가 전체 구간 수입니다. 체력 100% 구간을 포함합니다.")]
        [SerializeField] private HealthBand[] _healthBands =
        {
            new() { MaxHealthPercent = 100f, ProjectileCount = 5, Repetitions = 1 },
            new() { MaxHealthPercent = 50f, ProjectileCount = 5, Repetitions = 2 }
        };

        private readonly List<PreparedShot> _prepared = new();
        private Health _health;
        private BossEncounter _encounter;
        private Transform _formation;
        private PooledProjectile2D _prefab;
        private SceneProjectilePool _pool;
        private HealthBand _selected;
        private float _projectileRadius;
        private float _spreadStartedAt;
        private float _nextActionAt;
        private int _nextShot;
        private int _remainingVolleys;

        bool IBossRecoveryAction.IsComplete => _remainingVolleys == 0;

        internal void Initialize(Health health, BossEncounter encounter)
        {
            _health = health;
            _encounter = encounter;
            _formation = _firstShoulder.parent;
            _prefab = _projectile.Prefab.GetComponent<PooledProjectile2D>();
            _projectileRadius = _prefab.GetComponent<CircleCollider2D>().radius;
        }

        internal void RecordLanding()
        {
            double scaledHealth = _health.CurrentHealth.Value * 100d;
            float closestLimit = float.PositiveInfinity;
            _selected = default;
            foreach (var band in _healthBands)
            {
                if (scaledHealth > _health.MaxHealth * (double)band.MaxHealthPercent || band.MaxHealthPercent >= closestLimit)
                    continue;

                _selected = band;
                closestLimit = band.MaxHealthPercent;
            }
        }

        void IBossRecoveryAction.Begin(BossAttackSO completedAttack)
        {
            if (completedAttack is not GroundedBossJumpAttackSO { Landed: true } || _selected.Repetitions <= 0)
                return;

            _pool = SceneProjectilePool.GetOrCreate(gameObject.scene, _prefab);
            _remainingVolleys = _selected.Repetitions;
            PrepareVolley(Time.time);
        }

        void IBossRecoveryAction.Tick(float now)
        {
            if (_remainingVolleys == 0)
                return;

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

            Launch(_prepared[_nextShot++].Projectile);
            if (_nextShot < _prepared.Count)
            {
                _nextActionAt = now + _shotInterval;
                return;
            }

            _prepared.Clear();
            _remainingVolleys--;
            _nextActionAt = now + _volleyInterval;
        }

        void IBossRecoveryAction.End() => CancelPrepared();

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
        }

        private void PrepareVolley(float now)
        {
            _nextShot = 0;
            _spreadStartedAt = now;
            _nextActionAt = now + _spreadDuration;
            Vector3 first = _firstShoulder.localPosition;
            Vector3 last = _lastShoulder.localPosition;

            for (int i = 0; i < _selected.ProjectileCount; i++)
            {
                float step = _selected.ProjectileCount == 1 ? 0.5f : (float)i / (_selected.ProjectileCount - 1);
                float angle = Mathf.PI * step;
                float across = (1f - Mathf.Cos(angle)) * 0.5f;
                Vector3 end = Vector3.Lerp(first, last, across) + Vector3.up * (Mathf.Sin(angle) * _arcHeight);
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
                direction, Mathf.Abs(deltaX), _projectile.ObstacleMask);
            if (hit.collider != null)
                worldPoint.x = centerX + direction.x * Mathf.Max(0f, hit.distance - 0.01f);
            return _formation.InverseTransformPoint(worldPoint);
        }

        private void SpreadPrepared(float now)
        {
            float progress = Mathf.Clamp01((now - _spreadStartedAt) / _spreadDuration);
            foreach (var shot in _prepared)
                shot.Projectile.transform.localPosition = Vector3.Lerp(shot.Start, shot.End, progress);
        }

        private void Launch(PooledProjectile2D projectile)
        {
            Vector3 start = projectile.transform.position;
            Vector2 direction = _encounter.PlayerPosition - (Vector2)start;
            if (direction == Vector2.zero)
                direction = _formation.TransformVector(Vector3.right);
            direction.Normalize();
            float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
            projectile.transform.SetParent(_pool.transform, false);
            projectile.transform.SetPositionAndRotation(start, Quaternion.Euler(0f, 0f, angle));
            projectile.Initialize(_projectile, direction, _damage, _targetMask, start);
        }
    }
}
