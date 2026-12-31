namespace ProjectRE
{
    using System.Collections;
    using UnityEngine;

    // 가시에 닿은 Player를 현재 맵의 복귀 지점으로 옮기는 절차. 맵을 다시 로드하지 않아 적과 발판 상태가 유지된다.
    public class HazardReturnFlow
    {
        private readonly ScreenTransition _transition;
        private readonly MapEntryService _mapEntry;
        private readonly PlayerSpawnManager _spawnManager;
        private readonly CameraManager _camera;
        private readonly PlayerManager _player;
        private readonly float _inputLockTime;

        public HazardReturnFlow(ScreenTransition transition, MapEntryService mapEntry,
            PlayerSpawnManager spawnManager, CameraManager camera, PlayerManager player, float inputLockTime)
        {
            _transition = transition;
            _mapEntry = mapEntry;
            _spawnManager = spawnManager;
            _camera = camera;
            _player = player;
            _inputLockTime = inputLockTime;
        }

        public IEnumerator Return()
        {
            // 누르고 있던 이동키로 화면이 보이기 전에 다시 가시로 걸어가지 않게 한다.
            PlayerInput input = _player.Input;
            input.SetInputBlocked(true);
            yield return _transition.Cover(pauseFirst: true);

            // 무적 중에 닿으면 피격으로 끊기지 않은 Dash가 도착 후 이어지므로 먼저 끝낸다.
            _spawnManager.CurrentPlayer.ReturnToInitialState();
            _spawnManager.MoveCurrentPlayer(_mapEntry.HazardReturnPosition);
            _camera.ResetCameraPosition(_spawnManager.CurrentPlayer.transform.position);

            yield return _transition.RevealAndWait();
            yield return new WaitForSecondsRealtime(_inputLockTime);
            input.SetInputBlocked(false);
        }
    }
}
