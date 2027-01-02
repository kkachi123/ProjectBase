namespace ProjectRE
{
    using UnityEngine;

    /// <summary>상호작용하면 당긴 사실을 월드 상태에 기록하는 레버. 연결된 대상은 `LeverPulledCondition`으로 반응한다.</summary>
    [RequireComponent(typeof(Collider2D))]
    public sealed class Lever : MonoBehaviour, IInteractable
    {
        [Tooltip("게임 전체에서 고유한 Id입니다. `LeverPulledCondition`이 같은 Id를 씁니다. 저장 파일의 기록 키가 되므로 배포 후 바꾸지 않습니다.")]
        [SerializeField] private string _leverId;
        [SerializeField] private SoundCue _pullSound;

        public string ActionName => "당기기";

        public void Interact()
        {
            Managers.Instance.Sound.Play(_pullSound);
            Managers.Instance.World.AddRecord(MapRecordKey.ForLever(_leverId));
        }

        private void Reset()
        {
            GetComponent<Collider2D>().isTrigger = true;
            gameObject.layer = LayerMask.NameToLayer(LayerNames.Interact);
        }
    }
}
