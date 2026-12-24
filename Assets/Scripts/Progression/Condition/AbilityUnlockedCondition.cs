namespace ProjectRE
{
    using UnityEngine;

    /// <summary>지정한 능력을 얻었으면 만족하는 조건.</summary>
    public sealed class AbilityUnlockedCondition : ProgressCondition
    {
        [SerializeField] private AbilityDefinition _ability;

        public override bool IsMet(WorldState world) => world.IsUnlocked(_ability);
    }
}
