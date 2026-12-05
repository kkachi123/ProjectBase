namespace ProjectRE
{
    using UnityEngine;

    /// <summary>Player 방향으로 비행하며 장착 공격의 최단 사거리를 접근 목표로 삼는다.</summary>
    public class FlyingChaseState : AgentStateBase
    {
        private readonly FlyingMonsterStateData _data;
        public FlyingChaseState(FlyingMonsterStateData data) => _data = data;
        protected override void OnEnter() { }
        protected override void OnExecute(float deltaTime)
        {
            Vector2 delta = (Vector2)_data.Target.Root.position - (Vector2)_data.Owner.position;
            float stopDistance = _data.Attack.ClosestAttackDistance;
            if (delta.magnitude <= stopDistance)
                _data.MovementHandler.Stop();
            else
                _data.MoveTowards((Vector2)_data.Target.Root.position - delta.normalized * stopDistance, deltaTime, _data.Behavior.ChaseSpeed);
        }
        protected override void OnExit() => _data.MovementHandler.Stop();
    }
}
