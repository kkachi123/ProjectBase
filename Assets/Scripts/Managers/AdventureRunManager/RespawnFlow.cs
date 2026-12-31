namespace ProjectRE
{
    using System.Collections;
    using UnityEngine.SceneManagement;

    // 사망 후 체크포인트 맵을 다시 로드해 맵 상태를 초기화하고 새 Player로 시작하는 절차.
    public class RespawnFlow
    {
        private readonly ScreenTransition _transition;
        private readonly MapEntryService _mapEntry;
        private readonly PlayerSpawnManager _spawnManager;
        private readonly RunPlayerSpawner _playerSpawner;

        public RespawnFlow(ScreenTransition transition, MapEntryService mapEntry,
            PlayerSpawnManager spawnManager, RunPlayerSpawner playerSpawner)
        {
            _transition = transition;
            _mapEntry = mapEntry;
            _spawnManager = spawnManager;
            _playerSpawner = playerSpawner;
        }

        public IEnumerator Respawn(string sceneName, string entryId, Scene playScene)
        {
            yield return _transition.Cover(pauseFirst: false);

            // 이전 Player의 입력·HUD 등록이 새 Player 등록 뒤에 해제되지 않도록 제거를 먼저 끝낸다.
            _spawnManager.ClearCurrentPlayer();
            yield return null;

            yield return _mapEntry.Enter(sceneName, entryId);
            yield return _playerSpawner.Spawn(_mapEntry.EntryPosition, playScene);

            _transition.Reveal();
        }
    }
}
