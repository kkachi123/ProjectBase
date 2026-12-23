namespace ProjectRE
{
    using UnityEngine;

    /// <summary>세 높이 중 한 곳을 비우고 예고한 두 경로로 투사체를 발사한다.</summary>
    [CreateAssetMenu(menuName = "Boss/Follow-Up/Lane Projectile")]
    public sealed class BossLaneProjectileFollowUpSO : BossFollowUpAttackSO, IBossFollowUpPathPreview
    {
        [SerializeField] private ProjectileDataSO _projectile;
        [SerializeField] private BoxCollider2D _projectileBox;
        [SerializeField, Min(0f)] private float _projectileDamage = 2f;
        [SerializeField, Min(0f)] private float _horizontalOffset = 2.9f;
        [SerializeField, Tooltip("보스 원점에서 가장 낮은 투사체의 아래쪽까지 거리입니다.")]
        private float _groundClearance = 0.05f;
        [SerializeField, Tooltip("하단이 안전할 때 두 투사체가 시작되는 높이입니다.")]
        private float _lowerSafeHeight = 2.1f;
        [SerializeField, Tooltip("중단이 안전할 때 위쪽 투사체의 아래쪽 높이입니다.")]
        private float _middleSafeTop = 4.2f;
        [SerializeField] private LayerMask _projectileTargets;

        private Vector2 _firstPosition;
        private Vector2 _secondPosition;

        // 중단을 비울 때만 투사체를 벌리고 나머지는 판정 높이만큼 붙여 배치한다.
        void IBossFollowUpPathPreview.PreparePaths(Vector2 origin, float attackDirection, AttackRangeIndicator2D indicator)
        {
            int safe = Random.Range(0, 3);
            Vector2 size = Vector2.Scale(_projectileBox.size, _projectile.Prefab.transform.localScale);
            Vector2 direction = Vector2.right * attackDirection;
            float firstHeight = (safe == 0 ? _lowerSafeHeight : _groundClearance) + size.y * 0.5f;
            float secondHeight = safe == 1 ? _middleSafeTop + size.y * 0.5f : firstHeight + size.y;
            Rect first = PreparePath(origin, direction, size, firstHeight, out _firstPosition);
            Rect second = PreparePath(origin, direction, size, secondHeight, out _secondPosition);
            indicator.ShowPaths(first, second);
        }

        // 장애물이 발사 위치보다 가까워도 장벽 바깥에서 투사체가 생성되지 않도록 경로를 자른다.
        private Rect PreparePath(Vector2 origin, Vector2 direction, Vector2 size, float height, out Vector2 position)
        {
            Vector2 start = origin + Vector2.up * height;
            float reach = _horizontalOffset + _projectile.Speed * _projectile.Lifetime;
            var hit = Physics2D.BoxCast(start, size, 0f, direction, reach, _projectile.ObstacleMask);
            if (hit.collider != null)
                reach = hit.distance;

            float offset = Mathf.Min(_horizontalOffset, reach);
            position = start + direction * offset;
            float travel = reach - offset;
            Vector2 center = position + direction * (travel * 0.5f);
            size.x += travel;
            return new Rect(center - size * 0.5f, size);
        }

        // 준비한 위치에서 두 투사체를 동시에 발사하고 발사음은 한 번만 재생한다.
        internal override void Execute(BossAttackContext context, float attackDirection)
        {
            Quaternion rotation = Quaternion.Euler(0f, attackDirection < 0f ? 180f : 0f, 0f);
            Vector2 direction = Vector2.right * attackDirection;
            var first = Instantiate(_projectile.Prefab, _firstPosition, rotation);
            var second = Instantiate(_projectile.Prefab, _secondPosition, rotation);
            first.Initialize(_projectile, direction, _projectileDamage, _projectileTargets, context.Owner.position);
            second.Initialize(_projectile, direction, _projectileDamage, _projectileTargets, context.Owner.position,
                playLaunchSound: false);
        }
    }
}
