namespace ProjectRE
{
    using UnityEngine;

    /// <summary>진입할 때 최초 복귀 지점 주변에서 XY 순찰 목적지를 하나 고른다.</summary>
    public class FlyingPatrolState : AgentStateBase
    {
        private readonly FlyingMonsterStateData _data;
        private Vector2 _destination;
        public bool Arrived => Vector2.Distance(_data.Owner.position, _destination) <= _data.Behavior.ArrivalDistance;
        public FlyingPatrolState(FlyingMonsterStateData data) => _data = data;
        protected override void OnEnter() => _destination = _data.Home + UnityEngine.Random.insideUnitCircle * _data.Behavior.PatrolRadius;
        protected override void OnExecute(float deltaTime) => _data.MoveTowards(_destination, deltaTime);
        protected override void OnExit() => _data.MovementHandler.Stop();
    }
}
