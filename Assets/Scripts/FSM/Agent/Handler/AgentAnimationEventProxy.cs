namespace ProjectRE
{
    using UnityEngine;

    public enum AnimEventType
    {
        OnFrame,
        End
    }

    public class AgentAnimationEventProxy : MonoBehaviour
    {
        private IAgentAnimationListener _controller;

        public void Initialize(IAgentAnimationListener controller)
        {
            _controller = controller;
        }
        /// <summary>Clip Event의 정수 인자를 전달한다. 콤보 단계나 공격 신호의 의미는 수신 측에서 해석한다.</summary>
        public virtual void OnAnimationOnFrame(int intParameter) => _controller.OnAnimationEvent(AnimEventType.OnFrame, intParameter);
        public virtual void OnAnimationEnd() => _controller.OnAnimationEvent(AnimEventType.End);
    }
}
