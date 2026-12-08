namespace ProjectRE
{
using UnityEngine;

// 상호작용하면 대상 맵 Scene의 입장 위치로 이동하는 문. Interact 레이어의 Trigger Collider가 필요하다.
[RequireComponent(typeof(Collider2D))]
public class MapDoor : MonoBehaviour, IInteractable
{
    [SerializeField] private string _targetScene;
    [SerializeField] private string _targetEntryId;
    [SerializeField] private bool _isLocked;

    public bool IsLocked => _isLocked;

    public void SetLocked(bool locked) => _isLocked = locked;

    public void Interact()
    {
        if (_isLocked) return;

        AdventureRunManager run = Managers.Instance != null ? Managers.Instance.AdventureRun : null;
        if (run == null) return;

        run.TravelTo(_targetScene, _targetEntryId);
    }

    private void Reset()
    {
        GetComponent<Collider2D>().isTrigger = true;
        gameObject.layer = LayerMask.NameToLayer("Interact");
    }
}
}
