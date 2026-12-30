namespace ProjectRE
{
    using UnityEngine;

    /// <summary>착지한 무기의 양옆에 바깥쪽으로 번지는 충격파를 하나씩 놓는다.</summary>
    [CreateAssetMenu(menuName = "Boss/Follow-Up/Shockwave")]
    public sealed class BossShockwaveFollowUpSO : BossFollowUpAttackSO
    {
        [SerializeField] private GroundShockwave2D _wave;
        [SerializeField, Min(0f)] private float _damage = 2f;
        [SerializeField] private LayerMask _targetMask;
        [SerializeField, Tooltip("보스 원점에서 무기가 꽂힌 자리까지 앞쪽 거리입니다.")]
        private float _centerOffset;
        [SerializeField, Min(0f), Tooltip("무기가 꽂힌 자리에서 각 충격파가 시작되는 거리입니다.")]
        private float _halfGap;

        internal override void Execute(BossAttackContext context, float attackDirection)
        {
            // 도약하며 돌아설 수 있어 공격 시작 방향이 아닌 지금 보는 쪽을 쓴다.
            Vector3 center = context.Owner.position + Vector3.right * (_centerOffset * context.Owner.localScale.x);
            Spread(center, 1f);
            Spread(center, -1f);
        }

        private void Spread(Vector3 center, float direction)
            => Instantiate(_wave, center + Vector3.right * (_halfGap * direction), Quaternion.identity)
                .Launch(direction, _damage, _targetMask);
    }
}
