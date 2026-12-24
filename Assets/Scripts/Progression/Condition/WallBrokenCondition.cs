namespace ProjectRE
{
    using UnityEngine;

    /// <summary>벽이 부서졌으면 만족하는 조건.</summary>
    public sealed class WallBrokenCondition : ProgressCondition
    {
        [SerializeField] private BreakableWall _wall;

        public override bool IsMet(WorldState world) => _wall.IsBroken(world);
    }
}
