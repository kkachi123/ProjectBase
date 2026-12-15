namespace ProjectRE
{
    using UnityEngine;

    /// <summary>세 높이 중 한 곳을 비우고 예고한 두 경로로 검기를 발사한다.</summary>
    [CreateAssetMenu(menuName = "Boss/Follow-Up/Sword Wave")]
    public sealed class BossSwordWaveFollowUpSO : BossFollowUpAttackSO, IBossFollowUpPathPreview
    {
        [SerializeField] private ProjectileDataSO _projectile;
        [SerializeField] private BoxCollider2D _projectileBox;
        [SerializeField, Min(0f)] private float _projectileDamage = 2f;
        [SerializeField, Min(0f)] private float _horizontalOffset = 2.9f;
        [SerializeField, Tooltip("보스 원점 기준 하단·중단·상단 검기의 중심 높이입니다.")]
        private Vector3 _laneHeights = new(0.65f, 2.5f, 4.6f);
        [SerializeField] private LayerMask _projectileTargets;

        private Vector2 _firstPosition;
        private Vector2 _secondPosition;

        // 매 타격마다 안전 구간 하나를 제외하고 두 발사 위치와 경고 범위를 함께 계산한다.
        void IBossFollowUpPathPreview.PreparePaths(Vector2 origin, float attackDirection, AttackRangeIndicator2D indicator)
        {
            int safe = Random.Range(0, 3);
            Vector2 size = Vector2.Scale(_projectileBox.size, _projectile.Prefab.transform.localScale);
            Vector2 direction = Vector2.right * attackDirection;
            Rect first = PreparePath(origin, direction, size, _laneHeights[(safe + 1) % 3], out _firstPosition);
            Rect second = PreparePath(origin, direction, size, _laneHeights[(safe + 2) % 3], out _secondPosition);
            indicator.ShowPaths(first, second);
        }

        // 장애물이 발사 위치보다 가까워도 장벽 바깥에서 검기가 생성되지 않도록 경로를 자른다.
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

        // 준비한 위치에서 두 검기를 동시에 발사하고 발사음은 한 번만 재생한다.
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
