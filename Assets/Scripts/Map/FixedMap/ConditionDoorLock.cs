namespace ProjectRE
{
    using UnityEngine;

    /// <summary>진행 조건을 만족하면 열리는 문의 잠금.</summary>
    public sealed class ConditionDoorLock : DoorLock
    {
        [SerializeField] private ProgressCondition _condition;

        protected override bool TryUnlock(WorldState world) => _condition.IsMet(world);
    }
}
