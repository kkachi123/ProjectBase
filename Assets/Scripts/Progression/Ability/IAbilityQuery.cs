namespace ProjectRE
{
    /// <summary>능력 해금 여부 조회 계약.</summary>
    public interface IAbilityQuery
    {
        bool IsUnlocked(AbilityDefinition ability);
    }
}
