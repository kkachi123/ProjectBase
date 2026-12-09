namespace ProjectRE
{
using System.Collections;
using UnityEngine;

// 맵 Scene을 교체하고 입장 위치와 카메라 경계를 준비한다.
public class MapEntryService
{
    private readonly MapSceneLoader _loader;
    private readonly CameraManager _camera;

    // 마지막 Enter의 입장 위치.
    public Vector3 EntryPosition { get; private set; }

    public MapEntryService(MapSceneLoader loader, CameraManager camera)
    {
        _loader = loader;
        _camera = camera;
    }

    public IEnumerator Enter(string sceneName, string entryId)
    {
        yield return _loader.Load(sceneName);
        EntryPosition = _loader.CurrentMap.GetEntryPosition(entryId);
        _camera.SetBounds(_loader.CurrentMap.CameraBounds);
    }
}
}
