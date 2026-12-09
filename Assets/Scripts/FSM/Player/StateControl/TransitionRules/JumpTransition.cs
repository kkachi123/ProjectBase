namespace ProjectRE
{
    using System;

    /// <summary>점프 요청을 한 번 소비하며 평가 시점에 접지 중이면 JumpState로 전이한다.</summary>
    public class JumpTransition : InputRequestTransition
    {
        private readonly IAgentJumpInput _jumpInput;
        private readonly GroundDetector _groundDetector;

        public JumpTransition(IAgentJumpInput jumpInput, GroundDetector groundDetector)
            : base(keepRequestUntilStart: false)
        {
            _jumpInput = jumpInput;
            _groundDetector = groundDetector;
        }

        public override Type NextStateType => typeof(JumpState);

        protected override void AddRequestListener(Action onRequested) => _jumpInput.OnJumpRequested += onRequested;
        protected override void RemoveRequestListener(Action onRequested) => _jumpInput.OnJumpRequested -= onRequested;
        protected override bool CanStart() => _groundDetector.IsGrounded;
    }
}
