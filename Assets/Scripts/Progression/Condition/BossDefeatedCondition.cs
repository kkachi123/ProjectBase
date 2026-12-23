namespace ProjectRE
{
    using UnityEngine;

    /// <summary>지정한 보스를 처치했으면 만족하는 조건.</summary>
    public sealed class BossDefeatedCondition : ProgressCondition
    {
        [SerializeField] private BossProfile _boss;

        public override bool IsMet(WorldState world) => world.HasRecord(MapRecordKey.ForBoss(_boss));
    }
}
