namespace ProjectRE
{
    using System;

    /// <summary>순찰 목적지 도착 후 정지 대기로 전환.</summary>
    public class GroundedMonsterPatrolEndTransition : ITransitionRule
    {
        private readonly GroundedMonsterPatrolState _state;
        public Type NextStateType => typeof(GroundedMonsterPatrolWaitState);
        public GroundedMonsterPatrolEndTransition(GroundedMonsterPatrolState state) => _state = state;
        public bool ShouldTransition(float deltaTime) => _state.HasArrived;
    }

    /// <summary>순찰 대기 시간 종료 후 새 목적지 선택.</summary>
    public class GroundedMonsterPatrolWaitEndTransition : ITransitionRule
    {
        private readonly GroundedMonsterPatrolWaitState _state;
        public Type NextStateType => typeof(GroundedMonsterPatrolState);
        public GroundedMonsterPatrolWaitEndTransition(GroundedMonsterPatrolWaitState state) => _state = state;
        public bool ShouldTransition(float deltaTime) => _state.HasFinished;
    }

    /// <summary>대상 재인식 없이 상실 대기 종료 시 복귀.</summary>
    public class GroundedMonsterLostTargetWaitEndTransition : ITransitionRule
    {
        private readonly GroundedMonsterLostTargetWaitState _state;
        public Type NextStateType => typeof(GroundedMonsterReturnState);
        public GroundedMonsterLostTargetWaitEndTransition(GroundedMonsterLostTargetWaitState state) => _state = state;
        public bool ShouldTransition(float deltaTime) => _state.HasFinished;
    }

    /// <summary>초기 위치 도착 후 순찰 재개.</summary>
    public class GroundedMonsterReturnEndTransition : ITransitionRule
    {
        private readonly GroundedMonsterReturnState _state;
        public Type NextStateType => typeof(GroundedMonsterPatrolState);
        public GroundedMonsterReturnEndTransition(GroundedMonsterReturnState state) => _state = state;
        public bool ShouldTransition(float deltaTime) => _state.HasArrived;
    }
}
