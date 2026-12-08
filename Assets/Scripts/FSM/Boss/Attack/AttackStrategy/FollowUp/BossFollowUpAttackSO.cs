namespace ProjectRE
{
    using UnityEngine;

    /// <summary>주 공격을 정상 종료한 보스가 실행하는 후속 전략 설정.</summary>
    public abstract class BossFollowUpAttackSO : ScriptableObject
    {
        internal abstract void Execute(BossAttackContext context, float attackDirection);
    }
}
