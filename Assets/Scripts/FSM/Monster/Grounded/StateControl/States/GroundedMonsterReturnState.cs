namespace ProjectRE
{
    using UnityEngine;

    /// <summary>최초 Start 위치로 수평 복귀.</summary>
    public class GroundedMonsterReturnState : GroundedMonsterWalkState
    {
        public GroundedMonsterReturnState(Transform owner, GroundedMovementHandler2D movement, IGroundedAnimation animator,
            float homeX, float arrivalDistance)
            : base(owner, movement, animator, arrivalDistance, () => homeX) { }
    }
}
