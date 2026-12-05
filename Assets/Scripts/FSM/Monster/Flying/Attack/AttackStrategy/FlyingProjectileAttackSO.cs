namespace ProjectRE
{
    using UnityEngine;

    /// <summary>고정 방향 투사체 한 발 발사.</summary>
    [CreateAssetMenu(fileName = "FlyingProjectileAttack", menuName = "ProjectRE/Monster/Flying Projectile")]
    public class FlyingProjectileAttackSO : FlyingMonsterAttackSO
    {
        public ProjectileDataSO Projectile;
        [Tooltip("몬스터 원점에서 발사 방향으로 투사체 생성 위치를 옮기는 거리입니다.")]
        public float SpawnOffset = 0.55f;
        private bool _fired;

        public override void Begin(Vector2 direction)
        {
            base.Begin(direction);
            _fired = false;
            Vector2 start = (Vector2)Context.Owner.position + direction * SpawnOffset;
            float maxDistance = Projectile.Speed * Projectile.Lifetime;
            var wall = Physics2D.Raycast(start, direction, maxDistance, Projectile.ObstacleMask);
            Context.Indicator.ShowAimLine(start, start + direction * (wall.collider != null ? wall.distance : maxDistance));
        }

        public override void OnFrame(int parameter)
        {
            if (parameter != 1 || _fired) return;
            _fired = true;
            Context.Indicator.Hide();
            if (FirstHit is not AttackHitData hit) return;

            Vector2 origin = Context.Owner.position;
            Vector2 start = origin + Direction * SpawnOffset;
            float angle = Mathf.Atan2(Direction.y, Direction.x) * Mathf.Rad2Deg;
            var projectile = Instantiate(Projectile.Prefab, start, Quaternion.Euler(0f, 0f, angle));
            projectile.Initialize(Projectile, Direction, hit.damage, Context.TargetMask, origin);
        }
    }
}
