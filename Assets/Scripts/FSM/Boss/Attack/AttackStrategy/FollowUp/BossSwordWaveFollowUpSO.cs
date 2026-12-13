namespace ProjectRE
{
    using UnityEngine;

    /// <summary>고정 방향으로 검기를 발사하고 검기가 지나갈 경로를 계산한다.</summary>
    [CreateAssetMenu(menuName = "Boss/Follow-Up/Sword Wave")]
    public sealed class BossSwordWaveFollowUpSO : BossFollowUpAttackSO, IBossFollowUpPathPreview
    {
        [SerializeField] private ProjectileDataSO _projectile;
        [SerializeField] private BoxCollider2D _projectileBox;
        [SerializeField, Min(0f)] private float _projectileDamage = 2f;
        [SerializeField, Tooltip("보스 원점에서 바라보는 쪽과 위쪽을 기준으로 한 발사 위치입니다.")]
        private Vector2 _spawnOffset = new(1.2f, 1.2f);
        [SerializeField] private LayerMask _projectileTargets;

        internal override void Execute(BossAttackContext context, float attackDirection)
        {
            Vector2 origin = context.Owner.position;
            var (position, rotation) = GetLaunchPose(origin, attackDirection);
            var wave = Instantiate(_projectile.Prefab, position, rotation);
            wave.Initialize(_projectile, Vector2.right * attackDirection, _projectileDamage, _projectileTargets, origin);
        }

        bool IBossFollowUpPathPreview.TryGetPath(Vector2 origin, float attackDirection, out Vector2 center, out Vector2 size)
            => TryGetSwordWavePath(origin, attackDirection, out center, out size);

        private bool TryGetSwordWavePath(Vector2 origin, float attackDirection, out Vector2 center, out Vector2 size)
        {
            var (position, rotation) = GetLaunchPose(origin, attackDirection);
            var toWorld = Matrix4x4.TRS(position, rotation, _projectile.Prefab.transform.localScale);
            center = toWorld.MultiplyPoint3x4(_projectileBox.offset);
            Vector2 right = toWorld.MultiplyVector(Vector3.right);
            Vector2 up = toWorld.MultiplyVector(Vector3.up);
            size = Vector2.Scale(_projectileBox.size, new Vector2(right.magnitude, up.magnitude));
            float angle = Vector2.SignedAngle(Vector2.right, right);

            Vector2 direction = Vector2.right * attackDirection;
            float distance = _projectile.Speed * _projectile.Lifetime;
            RaycastHit2D obstacle = Physics2D.BoxCast(center, size, angle, direction, distance, _projectile.ObstacleMask);
            if (obstacle.collider != null)
                distance = obstacle.distance;
            if (distance <= 0f)
                return false;

            // 출발 상자와 도착 상자를 모두 덮도록 경로의 중심과 폭을 늘린다.
            center += direction * (distance * 0.5f);
            size.x += distance;
            return true;
        }

        private (Vector2 Position, Quaternion Rotation) GetLaunchPose(Vector2 origin, float attackDirection)
        {
            Vector2 position = origin + new Vector2(_spawnOffset.x * attackDirection, _spawnOffset.y);
            Quaternion rotation = Quaternion.Euler(0f, attackDirection < 0f ? 180f : 0f, 0f);
            return (position, rotation);
        }
    }
}
