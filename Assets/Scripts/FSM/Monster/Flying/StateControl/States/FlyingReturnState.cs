namespace ProjectRE
{
    using UnityEngine;

    /// <summary>최초 XY 위치로 복귀한다. 대상을 다시 감지하면 Factory의 전이로 추적을 재개한다.</summary>
    public class FlyingReturnState : AgentStateBase
    {
        private readonly FlyingMonsterStateData _data;
        public bool Arrived => Vector2.Distance(_data.Owner.position, _data.Home) <= _data.Behavior.ArrivalDistance;
        public FlyingReturnState(FlyingMonsterStateData data) => _data = data;
        protected override void OnEnter() { }
        protected override void OnExecute(float deltaTime) => _data.MoveTowards(_data.Home, deltaTime);
        protected override void OnExit() => _data.MovementHandler.Stop();
    }
}
