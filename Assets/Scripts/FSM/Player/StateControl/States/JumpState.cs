namespace ProjectRE
{
    /// <summary>
    /// 진입할 때 상승을 시작하고 상승 중 이동을 처리한다. 정점 이후 낙하 전이는 Factory가 판단한다.
    /// 도약 방식과 방향 입력 허용 여부는 파생 State에서 바꿀 수 있다.
    /// </summary>
    public class JumpState : AgentStateBase
    {
        private readonly IGroundedAnimation _groundedAnimation;
        private readonly IAirborneAnimation _airborneAnimation;
        private readonly GroundedMovementHandler2D _movementHandler;
        private readonly IAgentMovementInput _moveInput;
        private readonly PlayerJumpRise2D _jumpRise;
    
        public JumpState(IGroundedAnimation groundedAnimation, IAirborneAnimation airborneAnimation, GroundedMovementHandler2D movementHandler,
            IAgentMovementInput moveInput, PlayerJumpRise2D jumpRise)
        {
            _groundedAnimation = groundedAnimation;
            _airborneAnimation = airborneAnimation;
            _movementHandler = movementHandler;
            _moveInput = moveInput;
            _jumpRise = jumpRise;
        }

        protected override void OnEnter() 
        {
            _groundedAnimation.SetGrounded(false);
            _airborneAnimation.SetFall(false);
            _airborneAnimation.SetJump(true);
            Launch();
        }

        protected override void OnExecute(float deltaTime)
        {
            if (CanSteer)
                _movementHandler.HandleMove(_moveInput.GetMovementInput());
        }

        protected override void OnExit()
        {
            _airborneAnimation.SetJump(false);
        }

        protected virtual bool CanSteer => true;

        protected virtual void Launch() => _jumpRise.Begin();
    }
}
