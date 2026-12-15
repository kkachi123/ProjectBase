namespace ProjectRE
{
    /// <summary>일반 몬스터의 자동 공격 선택에 필요한 사거리 계약.</summary>
    public abstract class MonsterAttackSO : EnemyAttackSO
    {
        public abstract float MaxAttackDistance { get; }
    }
}
