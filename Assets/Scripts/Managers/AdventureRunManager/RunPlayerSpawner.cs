namespace ProjectRE
{
    using System.Collections;
    using UnityEngine;
    using UnityEngine.SceneManagement;

    // Run에서 쓸 Player를 생성해 Play 씬에 두고, 첫 프레임이 지난 뒤 등록·카메라 연결까지 마친다.
    public class RunPlayerSpawner
    {
        private readonly PlayerSpawnManager _spawnManager;
        private readonly CameraManager _camera;

        public RunPlayerSpawner(PlayerSpawnManager spawnManager, CameraManager camera)
        {
            _spawnManager = spawnManager;
            _camera = camera;
        }

        public IEnumerator Spawn(Vector3 position, Scene playScene)
        {
            PlayerController player = _spawnManager.Spawn(position);

            // 맵 교체 시 함께 Unload되지 않도록 Player를 Play 씬에 둔다.
            SceneManager.MoveGameObjectToScene(player.gameObject, playScene);

            // 생성 프레임의 Start로 첫 State에 진입한 뒤 등록한다. 리스폰 중 timeScale 0이어도 프레임은 진행된다.
            yield return null;

            _spawnManager.RegisterCurrentPlayer();
            _camera.BindTarget(player.transform);
        }
    }
}
