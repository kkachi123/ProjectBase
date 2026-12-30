namespace ProjectRE
{
    using UnityEngine;

    /// <summary>같은 맵의 지키는 적을 모두 쓰러뜨렸으면 만족하는 조건.</summary>
    public sealed class GuardDefeatedCondition : ProgressCondition
    {
        [SerializeField] private GuardDefeatRecord _guards;

        public override bool IsMet(WorldState world) => world.HasRecord(_guards.RecordKey);
    }
}
