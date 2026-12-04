namespace ProjectRE
{
    using UnityEngine;

    public class FlyingPatrolWaitState : MonsterWaitState
    {
        public FlyingPatrolWaitState(IAgentMovementStop movement, FlyingMonsterBehaviorDataSO data)
            : base(movement, () => Random.Range(data.PatrolWaitMin, data.PatrolWaitMax)) { }
    }
}
