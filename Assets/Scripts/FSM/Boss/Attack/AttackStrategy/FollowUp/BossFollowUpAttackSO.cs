namespace ProjectRE
{
    using UnityEngine;

    /// <summary>주 공격의 타격 직후 실행하는 후속 전략 설정.</summary>
    public abstract class BossFollowUpAttackSO : ScriptableObject
    {
        internal abstract void Execute(BossAttackContext context, float attackDirection);
    }

    /// <summary>후속 공격의 사각형 경로 경고를 계산한다.</summary>
    internal interface IBossFollowUpPathPreview
    {
        bool TryGetPath(Vector2 origin, float attackDirection, out Vector2 center, out Vector2 size);
    }
}
