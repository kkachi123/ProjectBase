namespace ProjectRE
{
    using UnityEngine;

    /// <summary>최초 위치 주변의 무작위 목적지로 순찰.</summary>
    public class GroundedMonsterPatrolState : GroundedMonsterWalkState
    {
        public GroundedMonsterPatrolState(Transform owner, GroundedMovementHandler2D movement, IGroundedAnimation animator,
            GroundedMonsterBehaviorDataSO data, float homeX)
            : base(owner, movement, animator, data.ArrivalDistance,
                () => homeX + Random.Range(-data.PatrolRadius, data.PatrolRadius)) { }
    }
}
