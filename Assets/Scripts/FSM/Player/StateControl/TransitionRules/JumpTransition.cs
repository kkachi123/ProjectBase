namespace ProjectRE
{
    using System;

    /// <summary>기억한 점프 입력이 남아 있을 때 시작 조건을 만족하면 입력을 쓰고 지정한 점프 State로 전이한다.</summary>
    public class JumpTransition : ITransitionRule
    {
        private readonly JumpRequestBuffer _requestBuffer;
        private readonly Func<bool> _canStart;

        public JumpTransition(JumpRequestBuffer requestBuffer, Func<bool> canStart, Type nextStateType)
        {
            _requestBuffer = requestBuffer;
            _canStart = canStart;
            NextStateType = nextStateType;
        }

        public Type NextStateType { get; }

        public bool ShouldTransition(float deltaTime)
        {
            if (!_requestBuffer.HasRequest || !_canStart())
                return false;

            _requestBuffer.Consume();
            return true;
        }
    }
}
