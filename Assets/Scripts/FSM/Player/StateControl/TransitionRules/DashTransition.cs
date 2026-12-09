namespace ProjectRE
{
    using System;

    /// <summary>Dash 요청을 한 번 소비하며 시작 가능하면 DashState로 전이한다.</summary>
    public class DashTransition : InputRequestTransition
    {
        private readonly IAgentDashInput _dashInput;
        private readonly PlayerDashHandler2D _dashHandler;

        public DashTransition(IAgentDashInput dashInput, PlayerDashHandler2D dashHandler)
            : base(keepRequestUntilStart: false)
        {
            _dashInput = dashInput;
            _dashHandler = dashHandler;
        }

        public override Type NextStateType => typeof(DashState);

        protected override void AddRequestListener(Action onRequested) => _dashInput.OnDashRequested += onRequested;
        protected override void RemoveRequestListener(Action onRequested) => _dashInput.OnDashRequested -= onRequested;
        protected override bool CanStart() => _dashHandler.CanStartDash();
    }
}
