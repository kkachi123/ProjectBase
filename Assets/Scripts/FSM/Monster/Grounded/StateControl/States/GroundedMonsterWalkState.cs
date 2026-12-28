namespace ProjectRE
{
    using System;
    using UnityEngine;

    /// <summary>순찰·복귀가 공유하는 목적지까지의 수평 걷기와 도착 판정.</summary>
    /// <remarks>목적지는 진입마다 한 번 구한다. 도착 후 전이는 Factory에서 연결한다.</remarks>
    public abstract class GroundedMonsterWalkState : AgentStateBase
    {
        private readonly Transform _owner;
        private readonly GroundedMovementHandler2D _movement;
        private readonly IGroundedAnimation _animator;
        private readonly float _arrivalDistance;
        private readonly Func<float> _getDestinationX;
        private float _destinationX;

        public bool HasArrived => Mathf.Abs(_destinationX - _owner.position.x) <= _arrivalDistance;

        protected GroundedMonsterWalkState(Transform owner, GroundedMovementHandler2D movement, IGroundedAnimation animator,
            float arrivalDistance, Func<float> getDestinationX)
        {
            _owner = owner;
            _movement = movement;
            _animator = animator;
            _arrivalDistance = arrivalDistance;
            _getDestinationX = getDestinationX;
        }

        protected override void OnEnter()
        {
            _destinationX = _getDestinationX();
            _animator.SetGrounded(true);
        }

        protected override void OnExecute(float deltaTime)
        {
            _movement.HandleMove(new Vector2(Mathf.Sign(_destinationX - _owner.position.x), 0f));
            _animator.SetMoveSpeed(1f);
        }

        protected override void OnExit()
        {
            _movement.Stop();
            _animator.SetMoveSpeed(0f);
            _animator.SetGrounded(false);
        }
    }
}
