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
        }

        public override void OnFrame(int parameter)
        {
            if (parameter != 1 || _fired) return;
            _fired = true;
            Vector2 origin = Context.Owner.position;
            ProjectileLauncher2D.Launch(Projectile, origin + Direction * SpawnOffset, Direction, Hits[0].damage,
                Context.TargetMask, origin);
        }
    }
}
