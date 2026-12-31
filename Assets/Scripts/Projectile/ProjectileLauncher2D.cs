namespace ProjectRE
{
    using UnityEngine;

    /// <summary>투사체 한 발을 새로 만들어 정한 방향으로 쏜다.</summary>
    internal static class ProjectileLauncher2D
    {
        /// <summary>shooterPosition은 맞은 대상이 밀려날 방향의 기준이다.</summary>
        public static void Launch(ProjectileDataSO projectile, Vector2 start, Vector2 direction, float damage,
            LayerMask targetMask, Vector2 shooterPosition)
        {
            float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
            Object.Instantiate(projectile.Prefab, start, Quaternion.Euler(0f, 0f, angle))
                .Initialize(projectile, direction, damage, targetMask, shooterPosition);
        }
    }
}
