namespace ProjectRE
{
    using System;
    using UnityEngine;

    /// <summary>순찰·상실 대기가 공유하는 이동 정지와 타이머.</summary>
    /// <remarks>진입마다 대기 시간을 구한다. 지상 대기 자세와 전이 조건은 Factory에서 연결한다.</remarks>
    public abstract class MonsterWaitState : AgentStateBase
    {
        private readonly IAgentMovementStop _movement;
        private readonly Func<float> _getDuration;
        private readonly Action _enterPose;
        private readonly Action _exitPose;
        private float _endTime;

        public bool HasFinished => Time.time >= _endTime;

        protected MonsterWaitState(IAgentMovementStop movement, Func<float> getDuration,
            Action enterPose = null, Action exitPose = null)
        {
            _movement = movement;
            _getDuration = getDuration;
            _enterPose = enterPose;
            _exitPose = exitPose;
        }

        protected override void OnEnter()
        {
            _movement.Stop();
            _enterPose?.Invoke();
            _endTime = Time.time + _getDuration();
        }

        protected override void OnExecute(float deltaTime) { }
        protected override void OnExit() => _exitPose?.Invoke();
    }
}
