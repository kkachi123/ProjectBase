namespace ProjectRE
{
    using System;
    using UnityEngine;

    /// <summary>이동을 멈추고 진입 시 정한 시간까지 대기.</summary>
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
