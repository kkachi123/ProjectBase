namespace ProjectRE
{
    using UnityEngine;

    /// <summary>주 공격의 타격 직후 실행하는 후속 전략 설정.</summary>
    public abstract class BossFollowUpAttackSO : ScriptableObject
    {
        internal abstract void Execute(BossAttackContext context, float attackDirection);
    }

    /// <summary>발사할 경로를 확정하고 준비 중인 검기 두 줄을 표시한다.</summary>
    internal interface IBossFollowUpPathPreview
    {
        void PreparePaths(Vector2 origin, float attackDirection, AttackRangeIndicator2D indicator);
    }
}
