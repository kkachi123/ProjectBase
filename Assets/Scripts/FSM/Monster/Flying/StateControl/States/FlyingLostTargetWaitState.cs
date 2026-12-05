namespace ProjectRE
{
    /// <summary>교전 중 대상을 놓쳤을 때 재인식을 기다리는 고정 시간 대기.</summary>
    public class FlyingLostTargetWaitState : MonsterWaitState
    {
        public FlyingLostTargetWaitState(IAgentMovementStop movement, FlyingMonsterBehaviorDataSO data)
            : base(movement, () => data.LostTargetWait) { }
    }
}
