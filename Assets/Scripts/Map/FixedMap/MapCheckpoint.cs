namespace ProjectRE
{
using UnityEngine;

// Player가 닿으면 리스폰 위치로 기록되는 체크포인트. 같은 오브젝트의 MapEntryPoint를 리스폰 입장 위치로 쓴다.
// MapEntryPoint는 MapRoot._entryPoints에도 할당해야 리스폰 시 찾을 수 있다.
[RequireComponent(typeof(Collider2D))]
public class MapCheckpoint : MonoBehaviour
{
    [SerializeField] private MapEntryPoint _entry;
    [SerializeField] private SpriteRenderer _visual;
    [SerializeField] private Color _activeColor = new Color(0.3f, 0.9f, 1f);

    // 리스폰으로 맵이 다시 로드돼도 현재 체크포인트는 활성 상태로 표시한다.
    private void Start()
    {
        AdventureRunManager run = Managers.Instance != null ? Managers.Instance.AdventureRun : null;
        if (run == null || _entry == null || _visual == null) return;

        if (run.CheckpointScene == gameObject.scene.name && run.CheckpointEntryId == _entry.Id)
            _visual.color = _activeColor;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (_entry == null || Managers.Instance == null) return;

        PlayerController player = Managers.Instance.Player.CurrentPlayer;
        if (player == null || other.attachedRigidbody == null || other.attachedRigidbody.gameObject != player.gameObject) return;

        if (Managers.Instance.AdventureRun.SetCheckpoint(gameObject.scene.name, _entry.Id) && _visual != null)
            _visual.color = _activeColor;
    }

    private void Reset()
    {
        GetComponent<Collider2D>().isTrigger = true;
        _entry = GetComponent<MapEntryPoint>();
    }
}
}
