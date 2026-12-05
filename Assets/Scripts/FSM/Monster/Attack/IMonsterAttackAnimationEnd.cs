namespace ProjectRE
{
    /// <summary>몬스터 공격 State에서 애니메이션 종료를 전략 완료 판정으로 전달하는 계약.</summary>
    internal interface IMonsterAttackAnimationEnd
    {
        void OnAnimationEnd();
    }
}
