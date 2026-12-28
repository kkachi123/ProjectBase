namespace ProjectRE
{
    using UnityEngine;

    /// <summary>맵을 불러올 때 이미 처치한 보스만 숨긴다.</summary>
    public sealed class BossDefeatOnLoad : MonoBehaviour
    {
        [SerializeField] private BossProfile _boss;
        [SerializeField] private GameObject _target;

        // 처치 순간의 사망 모션을 유지하도록 로드 시 한 번만 확인한다.
        private void Awake()
        {
            if (Managers.Instance.World.HasRecord(MapRecordKey.ForBoss(_boss)))
                _target.SetActive(false);
        }
    }
}
