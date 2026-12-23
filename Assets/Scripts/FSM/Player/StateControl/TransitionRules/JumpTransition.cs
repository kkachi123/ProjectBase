namespace ProjectRE
{
    using System;

    /// <summary>점프 요청을 한 번 소비하며 평가 시점에 시작 조건을 만족하면 지정한 점프 State로 전이한다.</summary>
    public class JumpTransition : InputRequestTransition
    {
        private readonly IAgentJumpInput _jumpInput;
        private readonly Func<bool> _canStart;

        public JumpTransition(IAgentJumpInput jumpInput, Func<bool> canStart, Type nextStateType)
            : base(keepRequestUntilStart: false)
        {
            _jumpInput = jumpInput;
            _canStart = canStart;
            NextStateType = nextStateType;
        }

        public override Type NextStateType { get; }

        protected override void AddRequestListener(Action onRequested) => _jumpInput.OnJumpRequested += onRequested;
        protected override void RemoveRequestListener(Action onRequested) => _jumpInput.OnJumpRequested -= onRequested;
        protected override bool CanStart() => _canStart();
    }
}
