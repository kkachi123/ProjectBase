namespace ProjectRE
{
using UnityEngine;

// 고정 맵 Scene의 루트. 로더와 Run은 이 컴포넌트를 통해 맵 정보를 읽는다.
public class MapRoot : MonoBehaviour
{
    [SerializeField] private MapEntryPoint[] _entryPoints = new MapEntryPoint[0];
    [Tooltip("카메라 화면이 벗어나지 않을 월드 영역. 지형 바깥 테두리에 맞춘다.")]
    [SerializeField] private Rect _cameraBounds = new Rect(-10f, -5f, 20f, 10f);

    public Rect CameraBounds => _cameraBounds;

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

    // 문·체크포인트의 입장 id 오타는 맵 제작 중 생길 수 있어 찾지 못하면 오류를 남긴다.
    public Vector3 GetEntryPosition(string id)
    {
        foreach (MapEntryPoint entry in _entryPoints)
        {
            if (entry.Id == id) return entry.transform.position;
        }

        Debug.LogError($"[MapRoot] Entry point '{id}' is missing in '{gameObject.scene.name}'.");
        return transform.position;
    }

    private void OnDrawGizmos()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireCube(_cameraBounds.center, _cameraBounds.size);
    }
}
}
