namespace ProjectRE
{
    /// <summary>진입할 때 한 번 도약하고 상승 중 이동을 처리한다. 정점 이후 낙하 전이는 Factory가 판단한다.</summary>
    public class JumpState : AgentStateBase
    {
        private readonly IGroundedAnimation _groundedAnimation;
        private readonly IAirborneAnimation _airborneAnimation;
        private readonly GroundedMovementHandler2D _movementHandler;
        private readonly IAgentMovementInput _moveInput;
    
        public JumpState(IGroundedAnimation groundedAnimation, IAirborneAnimation airborneAnimation, GroundedMovementHandler2D movementHandler, IAgentMovementInput moveInput)
        {
            _groundedAnimation = groundedAnimation;
            _airborneAnimation = airborneAnimation;
            _movementHandler = movementHandler;
            _moveInput = moveInput;
        }

        protected override void OnEnter() 
        {
            _groundedAnimation.SetGrounded(false);
            _airborneAnimation.SetFall(false);
            _airborneAnimation.SetJump(true);
            _movementHandler.HandleJump();
        }

        protected override void OnExecute(float deltaTime)
        {
            _movementHandler.HandleMove(_moveInput.GetMovementInput());
        }

        protected override void OnExit()
        {
            _airborneAnimation.SetJump(false);
        }
    }
}
