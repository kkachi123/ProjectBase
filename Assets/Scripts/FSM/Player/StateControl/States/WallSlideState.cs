namespace ProjectRE
{
    /// <summary>벽에 붙어 미끄러지는 동안의 이동과 자세를 관리한다. 벗어나는 조건은 Factory가 연결한다.</summary>
    public class WallSlideState : AgentStateBase
    {
        private readonly IWallSlideAnimation _animator;
        private readonly WallSlideHandler2D _slideHandler;

        public WallSlideState(IWallSlideAnimation animator, WallSlideHandler2D slideHandler)
        {
            _animator = animator;
            _slideHandler = slideHandler;
        }

        protected override void OnEnter()
        {
            _animator.SetWallSlide(true);
            _slideHandler.BeginSlide();
        }

        protected override void OnExecute(float deltaTime) => _slideHandler.ExecuteSlide();

        protected override void OnExit()
        {
            _slideHandler.EndSlide();
            _animator.SetWallSlide(false);
        }
    }
}
