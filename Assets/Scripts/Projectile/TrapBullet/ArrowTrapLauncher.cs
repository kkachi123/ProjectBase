namespace ProjectRE
{
    using System.Collections;
    using System.Collections.Generic;
    using UnityEngine;
    using UnityEngine.Pool;

    /// <summary>발사 시점과 방향을 관리하는 투명 함정 발사기.</summary>
    public sealed class ArrowTrapLauncher : MonoBehaviour
    {
        [SerializeField] private ArrowTrapProjectile _projectilePrefab;
        [SerializeField] private Transform _firePoint;
        [SerializeField] private bool _fireLeft;
        [SerializeField, Min(0f)] private float _initialDelay = 2f;
        [SerializeField, Min(0.01f)] private float _fireInterval = 2f;
        [SerializeField, Min(0.01f)] private float _projectileSpeed = 5f;
        [SerializeField, Min(0f)] private float _damage = 1f;
        [SerializeField, Min(0.01f)] private float _projectileLifetime = 4f;
        [SerializeField] private SoundCue _launchSound;

        private readonly HashSet<ArrowTrapProjectile> _projectiles = new();
        private ObjectPool<ArrowTrapProjectile> _projectilePool;

        private void Awake()
        {
            _projectilePool = new ObjectPool<ArrowTrapProjectile>(
                () => Instantiate(_projectilePrefab, transform),
                projectile => projectile.gameObject.SetActive(true),
                projectile => projectile.gameObject.SetActive(false),
                projectile => { if (projectile != null) Destroy(projectile.gameObject); },
                true, 4, 32);
        }

        private void OnEnable()
        {
            StartCoroutine(FireRepeatedly());
        }

        private IEnumerator FireRepeatedly()
        {
            yield return new WaitForSeconds(_initialDelay);
            while (true)
            {
                Vector3 localDirection = _fireLeft ? Vector3.left : Vector3.right;
                Vector2 direction = transform.TransformVector(localDirection).normalized;
                ArrowTrapProjectile projectile = _projectilePool.Get();
                projectile.transform.SetPositionAndRotation(_firePoint.position, Quaternion.identity);
                _projectiles.Add(projectile);
                projectile.Launch(this, direction, _projectileSpeed, _damage, _projectileLifetime);
                Managers.Instance.Sound.PlayAt(_launchSound, _firePoint.position);
                yield return new WaitForSeconds(_fireInterval);
            }
        }

        internal void Return(ArrowTrapProjectile projectile)
        {
            if (!_projectiles.Remove(projectile)) return;
            projectile.ResetForPool();
            _projectilePool.Release(projectile);
        }

        private void OnDisable()
        {
            StopAllCoroutines();
            foreach (ArrowTrapProjectile projectile in _projectiles)
            {
                if (projectile == null) continue;
                projectile.ResetForPool();
                _projectilePool.Release(projectile);
            }
            _projectiles.Clear();
        }

        private void OnDestroy() => _projectilePool?.Clear();
    }
}
