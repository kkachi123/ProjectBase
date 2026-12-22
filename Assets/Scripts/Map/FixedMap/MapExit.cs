namespace ProjectRE
{
    using UnityEngine;

    /// <summary>다른 맵 Scene으로 나가는 출구. 목적지를 갖고 이동을 요청하며, 언제 나갈지는 구현 클래스가 정한다.</summary>
    [RequireComponent(typeof(Collider2D))]
    public abstract class MapExit : MonoBehaviour
    {
        [SerializeField] private string _targetScene;
        [SerializeField] private string _targetEntryId;

        protected bool TryTravel() => Managers.Instance.AdventureRun.TravelTo(_targetScene, _targetEntryId);
    }
}
