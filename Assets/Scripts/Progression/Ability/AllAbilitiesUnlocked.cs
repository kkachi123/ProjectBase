namespace ProjectRE
{
    /// <summary>월드 상태가 없는 Scene(Managers 없이 실행한 InGame 등)에서 모든 능력을 허용한다.</summary>
    public class AllAbilitiesUnlocked : IAbilityQuery
    {
        public bool IsUnlocked(AbilityDefinition ability) => true;
    }
}
