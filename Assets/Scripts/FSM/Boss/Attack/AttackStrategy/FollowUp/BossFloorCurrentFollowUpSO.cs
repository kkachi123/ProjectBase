namespace ProjectRE
{
    using UniRx;
    using UnityEngine;

    /// <summary>친 자리의 양옆으로 바닥을 타고 달리는 전류를 하나씩 보낸다. 보스가 쓰러지면 함께 꺼진다.</summary>
    [CreateAssetMenu(menuName = "Boss/Follow-Up/Floor Current")]
    public sealed class BossFloorCurrentFollowUpSO : BossFollowUpAttackSO
    {
        [SerializeField] private ProjectileDataSO _projectile;
        [SerializeField, Min(0f)] private float _damage = 1f;
        [SerializeField] private LayerMask _targetMask;
        [SerializeField, Min(0f), Tooltip("보스 가운데에서 친 자리까지의 거리입니다.")]
        private float _centerOffset;
        [SerializeField, Min(0f), Tooltip("친 자리에서 각 전류가 시작되는 거리입니다.")]
        private float _halfGap;

        internal override void Execute(BossAttackContext context, float attackDirection)
        {
            Vector2 center = (Vector2)context.Owner.position + Vector2.right * (_centerOffset * attackDirection);
            Launch(context.Health, center, 1f);
            Launch(context.Health, center, -1f);
        }

        private void Launch(Health bossHealth, Vector2 center, float direction)
        {
            var current = Instantiate(_projectile.Prefab, center + Vector2.right * (_halfGap * direction),
                Quaternion.Euler(0f, direction < 0f ? 180f : 0f, 0f));
            current.Initialize(_projectile, Vector2.right * direction, _damage, _targetMask, center);
            bossHealth.IsDead.Where(dead => dead).TakeUntilDestroy(current).Subscribe(_ => current.BeginDeath());
        }
    }
}
