namespace ProjectRE
{
    /// <summary>벽을 차고 오르는 점프. 자세와 공중 이동은 일반 점프와 같다.</summary>
    public sealed class WallJumpState : JumpState
    {
        private readonly WallJumpHandler2D _jumpHandler;

        public WallJumpState(IGroundedAnimation groundedAnimation, IAirborneAnimation airborneAnimation,
            GroundedMovementHandler2D movementHandler, IAgentMovementInput moveInput, PlayerJumpRise2D jumpRise, WallJumpHandler2D jumpHandler)
            : base(groundedAnimation, airborneAnimation, movementHandler, moveInput, jumpRise)
        {
            _jumpHandler = jumpHandler;
        }

        protected override bool CanSteer => !_jumpHandler.IsSteeringLocked;

        protected override void Launch() => _jumpHandler.Jump();
    }
}
