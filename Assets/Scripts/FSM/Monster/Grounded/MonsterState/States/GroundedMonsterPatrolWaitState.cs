namespace ProjectRE
{
    using System;

    /// <summary>순찰 사이 정지·무작위 대기.</summary>
    public class GroundedMonsterPatrolWaitState : MonsterWaitState
    {
        public GroundedMonsterPatrolWaitState(IAgentMovementStop movement, GroundedMonsterBehaviorDataSO data,
            Action enterPose, Action exitPose)
            : base(movement, () => UnityEngine.Random.Range(data.PatrolWaitMin, data.PatrolWaitMax), enterPose, exitPose) { }
    }
}
