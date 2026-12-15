namespace ProjectRE
{
    /// <summary>보스 패턴을 시작할 수 있는 수평 거리 구간.</summary>
    [System.Flags]
    public enum BossAttackRange
    {
        None = 0,
        Close = 1 << 0,
        Middle = 1 << 1,
        Far = 1 << 2
    }
}
