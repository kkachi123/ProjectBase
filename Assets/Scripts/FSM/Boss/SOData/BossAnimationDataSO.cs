namespace ProjectRE
{
    /// <summary>모든 보스가 함께 쓰는 공격 파라미터 이름.</summary>
    public abstract class BossAnimationDataSO : AgentAnimationDataSO
    {
        public string IsAttackBool = "IsAttack";
        public string AttackTypeInt = "AttackType";
    }
}
