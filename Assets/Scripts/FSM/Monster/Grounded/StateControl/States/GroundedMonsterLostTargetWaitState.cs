namespace ProjectRE
{
    using System;

    /// <summary>교전 중 대상 상실 후 재인식 대기.</summary>
    public class GroundedMonsterLostTargetWaitState : MonsterWaitState
    {
        public GroundedMonsterLostTargetWaitState(IAgentMovementStop movement, GroundedMonsterBehaviorDataSO data,
            Action enterPose, Action exitPose)
            : base(movement, () => data.LostTargetWait, enterPose, exitPose) { }
    }
}
