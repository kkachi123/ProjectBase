namespace ProjectRE
{
    using UnityEngine;

    /// <summary>지정한 Id의 지름길이 열렸으면 만족하는 조건. 문이 없는 다른 Scene에서도 확인할 수 있다.</summary>
    public sealed class ShortcutOpenedCondition : ProgressCondition
    {
        [Tooltip("확인할 `ShortcutDoorLock`과 같은 Id입니다.")]
        [SerializeField] private string _shortcutId;

        public override bool IsMet(WorldState world) => world.HasRecord(MapRecordKey.ForShortcut(_shortcutId));
    }
}
