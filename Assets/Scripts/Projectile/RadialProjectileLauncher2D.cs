namespace ProjectRE
{
    using UniRx;
    using UnityEngine;
    using UnityEngine.SceneManagement;

    /// <summary>씬 풀에서 빌린 탄환을 한 점에서 부채꼴이나 곡선으로 발사한다. 쏜 쪽이 쓰러지면 날아가던 탄도 꺼진다.</summary>
    internal sealed class RadialProjectileLauncher2D
    {
        private readonly SceneProjectilePool _pool;
        private readonly ProjectileDataSO _projectile;
        private readonly float _damage;
        private readonly LayerMask _targetMask;
        private readonly Health _shooterHealth;

        public RadialProjectileLauncher2D(Scene scene, ProjectileDataSO projectile, float damage, LayerMask targetMask,
            Health shooterHealth)
        {
            _pool = SceneProjectilePool.GetOrCreate(scene, projectile.Prefab.GetComponent<PooledProjectile2D>());
            _projectile = projectile;
            _damage = damage;
            _targetMask = targetMask;
            _shooterHealth = shooterHealth;
        }

        /// <summary>한 번에 쏘는 탄을 모두 내보낸다. 발사음은 첫 탄에서만 낸다.</summary>
        public void Launch(Vector2 origin, RadialShotPattern pattern, int volley, float facing)
        {
            for (int shot = 0; shot < pattern.Count; shot++)
            {
                Vector2 direction = pattern.GetDirection(shot, volley, facing);
                float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
                Rent(origin, angle).Initialize(_projectile, direction, _damage, _targetMask, origin, playLaunchSound: shot == 0);
            }
        }

        /// <summary>한 발을 곡선을 따라 내보낸다.</summary>
        public void Launch(ProjectileCurve curve, bool playSounds)
        {
            Vector2 origin = curve.GetPosition(0f);
            Rent(origin, curve.GetAngle(0f)).Initialize(_projectile, curve, _damage, _targetMask, origin, playSounds);
        }

        // 쏜 쪽이 쓰러지면 꺼지게 하고, 풀로 돌아가며 꺼진 탄은 더 지켜보지 않는다.
        private PooledProjectile2D Rent(Vector2 origin, float angle)
        {
            var projectile = _pool.Rent();
            projectile.transform.SetPositionAndRotation(origin, Quaternion.Euler(0f, 0f, angle));
            projectile.PrepareHeld();
            _shooterHealth.IsDead.Where(dead => dead).TakeUntilDisable(projectile).Subscribe(_ => projectile.BeginDeath());
            return projectile;
        }
    }
}
