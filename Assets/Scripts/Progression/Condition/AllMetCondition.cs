namespace ProjectRE
{
    using System.Linq;
    using UnityEngine;

    /// <summary>묶은 조건을 모두 만족하면 만족하는 조건.</summary>
    public sealed class AllMetCondition : ProgressCondition
    {
        [SerializeField] private ProgressCondition[] _conditions;

        public override bool IsMet(WorldState world) => _conditions.All(condition => condition.IsMet(world));
    }
}
