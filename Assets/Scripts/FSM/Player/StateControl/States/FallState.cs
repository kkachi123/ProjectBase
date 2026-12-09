namespace ProjectRE
{
    /// <summary>낙하 자세와 공중 수평 이동을 처리한다. 착지와 공중 행동 전이는 Factory가 연결한다.</summary>
    public class FallState : AgentStateBase
    {
        private readonly IGroundedAnimation _groundedAnimation;
        private readonly IAirborneAnimation _airborneAnimation;
        private readonly GroundedMovementHandler2D _movementHandler;
        private readonly IAgentMovementInput _moveInput;

        public FallState(IGroundedAnimation groundedAnimation, IAirborneAnimation airborneAnimation, GroundedMovementHandler2D movementHandler, IAgentMovementInput moveInput)
        {
            _groundedAnimation = groundedAnimation;
            _airborneAnimation = airborneAnimation;
            _movementHandler = movementHandler;
            _moveInput = moveInput;
        }
        protected override void OnEnter()
        {
            _groundedAnimation.SetGrounded(false);
            _airborneAnimation.SetJump(false);
            _airborneAnimation.SetFall(true);
        }

        protected override void OnExecute(float deltaTime)
        {
            _movementHandler.HandleAirMove(_moveInput.GetMovementInput());
        }
        protected override void OnExit()
        {
            _airborneAnimation.SetFall(false);
        }

    }
}
