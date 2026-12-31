namespace ProjectRE
{
    using System.Collections;

    // 플레이 중 다른 맵 Scene의 입장 위치로 이동하는 절차: 화면 가림 → 맵 교체 → Player·카메라 이동 → 해제.
    public class MapTravelFlow
    {
        private readonly ScreenTransition _transition;
        private readonly MapEntryService _mapEntry;
        private readonly PlayerSpawnManager _spawnManager;
        private readonly CameraManager _camera;

        public MapTravelFlow(ScreenTransition transition, MapEntryService mapEntry,
            PlayerSpawnManager spawnManager, CameraManager camera)
        {
            _transition = transition;
            _mapEntry = mapEntry;
            _spawnManager = spawnManager;
            _camera = camera;
        }

        public IEnumerator Travel(string sceneName, string entryId)
        {
            yield return _transition.Cover(pauseFirst: true);
            yield return _mapEntry.Enter(sceneName, entryId);

            _spawnManager.MoveCurrentPlayer(_mapEntry.EntryPosition);
            _camera.ResetCameraPosition(_spawnManager.CurrentPlayer.transform.position);

            _transition.Reveal();
        }
    }
}
