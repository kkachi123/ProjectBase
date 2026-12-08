namespace ProjectRE
{
using UnityEngine;

// 고정 맵 Scene의 루트. 로더와 Run은 이 컴포넌트를 통해 맵 정보를 읽는다.
public class MapRoot : MonoBehaviour
{
    [SerializeField] private MapEntryPoint[] _entryPoints = new MapEntryPoint[0];

    // Scene 간 참조는 직렬화할 수 없으므로 로드된 맵이 상주 로더에 자신을 등록한다.
    private void Awake()
    {
        MapSceneLoader loader = Managers.Instance != null ? Managers.Instance.MapScene : null;
        if (loader != null) loader.Register(this);
    }

    private void OnDestroy()
    {
        MapSceneLoader loader = Managers.Instance != null ? Managers.Instance.MapScene : null;
        if (loader != null) loader.Unregister(this);
    }

    public bool TryGetEntry(string id, out Vector3 position)
    {
        foreach (MapEntryPoint entry in _entryPoints)
        {
            if (entry == null || entry.Id != id) continue;
            position = entry.transform.position;
            return true;
        }

        position = default;
        return false;
    }
}
}
