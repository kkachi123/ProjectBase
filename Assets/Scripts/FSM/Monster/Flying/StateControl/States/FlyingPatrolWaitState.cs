namespace ProjectRE
{
    using UnityEngine;

    /// <summary>순찰 사이마다 설정 범위에서 무작위 시간을 골라 공중에서 정지한다.</summary>
    public class FlyingPatrolWaitState : MonsterWaitState
    {
        public FlyingPatrolWaitState(IAgentMovementStop movement, FlyingMonsterBehaviorDataSO data)
            : base(movement, () => Random.Range(data.PatrolWaitMin, data.PatrolWaitMax)) { }
    }
}
