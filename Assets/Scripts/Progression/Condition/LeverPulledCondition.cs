namespace ProjectRE
{
    using UnityEngine;

    /// <summary>지정한 레버를 당겼으면 만족하는 조건. 다른 맵의 레버도 확인할 수 있다.</summary>
    public sealed class LeverPulledCondition : ProgressCondition
    {
        [Tooltip("확인할 `Lever`와 같은 Id입니다.")]
        [SerializeField] private string _leverId;

        public override bool IsMet(WorldState world) => world.HasRecord(MapRecordKey.ForLever(_leverId));
    }
}
