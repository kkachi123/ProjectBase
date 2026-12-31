namespace ProjectRE
{
    using System.Collections;
    using UnityEngine;

    // 맵 Scene을 교체하고 입장 위치·가시 복귀 지점·카메라 경계를 준비한다.
    public class MapEntryService
    {
        private readonly MapSceneLoader _loader;
        private readonly CameraManager _camera;

        // 마지막 Enter의 입장 위치.
        public Vector3 EntryPosition { get; private set; }

        // 가시에 닿으면 돌아올 위치. 맵에 들어올 때 입장 위치로 초기화된다.
        public Vector3 HazardReturnPosition { get; set; }

        public MapEntryService(MapSceneLoader loader, CameraManager camera)
        {
            _loader = loader;
            _camera = camera;
        }

        public IEnumerator Enter(string sceneName, string entryId)
        {
            yield return _loader.Load(sceneName);
            EntryPosition = _loader.CurrentMap.GetEntryPosition(entryId);
            HazardReturnPosition = EntryPosition;
            _camera.SetBounds(_loader.CurrentMap.CameraBounds);
        }
    }
}
