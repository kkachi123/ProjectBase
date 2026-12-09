namespace ProjectRE
{
    /// <summary>Title의 새 게임·이어하기 선택에 맞춰 월드 상태를 준비하고 게임 시작을 요청한다.</summary>
    public class GameStartService
    {
        private readonly WorldState _world;
        private readonly SaveService _save;
        private readonly SceneFlowManager _sceneFlow;

        public GameStartService(WorldState world, SaveService save, SceneFlowManager sceneFlow)
        {
            _world = world;
            _save = save;
            _sceneFlow = sceneFlow;
        }

        /// <summary>월드 상태를 비우고(저장도 빈 상태로 덮어씀) 시작 맵에서 시작한다.</summary>
        public void StartNewGame()
        {
            _world.Reset();
            _sceneFlow.StartGame();
        }

        /// <summary>저장을 불러와 마지막 체크포인트에서 시작한다. 저장이 있을 때만 호출한다.</summary>
        public void Continue()
        {
            _save.TryLoad();
            _sceneFlow.StartGame();
        }
    }
}
