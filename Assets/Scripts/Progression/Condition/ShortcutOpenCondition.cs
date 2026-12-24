namespace ProjectRE
{
    using UnityEngine;

    /// <summary>지름길이 열렸으면 만족하는 조건.</summary>
    public sealed class ShortcutOpenCondition : ProgressCondition
    {
        [SerializeField] private ShortcutDoorLock _shortcut;

        public override bool IsMet(WorldState world) => _shortcut.IsOpen(world);
    }
}
