namespace ProjectRE
{
using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

// 고정 맵 Scene을 Play 씬 위에 Additive로 하나만 로드한다.
public class MapSceneLoader : MonoBehaviour
{
    private MapRoot _registeredMap;

    public MapRoot CurrentMap { get; private set; }
    public string Error { get; private set; }

    // 로드된 맵 Scene의 MapRoot가 Awake에서 호출한다.
    public void Register(MapRoot map) => _registeredMap = map;

    public void Unregister(MapRoot map)
    {
        if (_registeredMap == map) _registeredMap = null;
        if (CurrentMap == map) CurrentMap = null;
    }

    // 현재 맵을 내리고 새 맵을 로드한다. 실패 시 CurrentMap은 null, Error에 사유를 남긴다.
    public IEnumerator Load(string sceneName)
    {
        Error = null;
        // 잘못된 이름이면 현재 맵을 유지한 채 실패한다.
        if (!Application.CanStreamedLevelBeLoaded(sceneName))
        {
            Error = $"Map scene '{sceneName}' is not in Build Settings.";
            yield break;
        }

        if (CurrentMap != null)
            yield return SceneManager.UnloadSceneAsync(CurrentMap.gameObject.scene);
        Clear();

        yield return SceneManager.LoadSceneAsync(sceneName, LoadSceneMode.Additive);
        MapRoot map = _registeredMap;
        if (map == null || map.gameObject.scene.name != sceneName)
        {
            Error = $"MapRoot is missing in '{sceneName}'.";
            yield return SceneManager.UnloadSceneAsync(sceneName);
            yield break;
        }

        // 맵에서 생성되는 오브젝트가 맵 Scene과 함께 정리되도록 Active Scene으로 둔다.
        SceneManager.SetActiveScene(map.gameObject.scene);
        CurrentMap = map;
    }

    // Title 복귀는 Single 로드로 맵 Scene까지 내리므로 기록만 비운다.
    public void Clear()
    {
        _registeredMap = null;
        CurrentMap = null;
    }
}
}
