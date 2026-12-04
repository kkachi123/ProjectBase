namespace ProjectRE
{
    public class FlyingLostTargetWaitState : MonsterWaitState
    {
        public FlyingLostTargetWaitState(IAgentMovementStop movement, FlyingMonsterBehaviorDataSO data)
            : base(movement, () => data.LostTargetWait) { }
    }
}
