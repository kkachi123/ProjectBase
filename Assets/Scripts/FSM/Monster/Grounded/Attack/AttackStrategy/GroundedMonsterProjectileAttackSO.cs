namespace ProjectRE
{
    using UnityEngine;

    /// <summary>시전을 시작할 때 정한 방향으로 투사체 한 발 발사.</summary>
    [CreateAssetMenu(fileName = "MonsterProjectileAttack", menuName = "ProjectRE/Monster/Attack/Projectile")]
    public class GroundedMonsterProjectileAttackSO : GroundedMonsterMotionAttackSO
    {
        public ProjectileDataSO Projectile;
        [Tooltip("몬스터 발밑에서 투사체가 생기는 위치입니다. 오른쪽을 볼 때 기준이며 왼쪽을 보면 좌우가 뒤집힙니다.")]
        public Vector2 SpawnOffset;
        private LayerMask _targetMask;
        private Vector2 _direction;

        public override void Initialize(GroundedMonsterAttackContext context, int animatorAttackType)
        {
            base.Initialize(context, animatorAttackType);
            _targetMask = context.HitHandler.TargetLayer;
        }

        /// <summary>대상을 향해 돌아선 뒤 생성 위치에서 대상까지의 방향을 고정한다.</summary>
        public override void Begin()
        {
            base.Begin();
            Vector2 toTarget = (Vector2)Target.Root.position - GetSpawnPosition();
            float facing = Motor.transform.localScale.x;
            // 대상이 생성 위치보다 안쪽에 있으면 뒤로 쏘지 않고 바라보는 쪽으로 수평 발사한다.
            _direction = toTarget.x * facing > 0f ? toTarget.normalized : new Vector2(facing, 0f);
        }

        /// <summary>시전 모션의 발사 Event에서 투사체 생성.</summary>
        public override void OnFrame(int intParameter)
        {
            Vector2 start = GetSpawnPosition();
            float angle = Mathf.Atan2(_direction.y, _direction.x) * Mathf.Rad2Deg;
            var projectile = Instantiate(Projectile.Prefab, start, Quaternion.Euler(0f, 0f, angle));
            projectile.Initialize(Projectile, _direction, Hits[0].damage, _targetMask, Motor.transform.position);
        }

        private Vector2 GetSpawnPosition()
        {
            Transform owner = Motor.transform;
            return (Vector2)owner.position + new Vector2(SpawnOffset.x * owner.localScale.x, SpawnOffset.y);
        }
    }
}
