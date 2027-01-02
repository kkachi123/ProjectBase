namespace ProjectRE
{
    using UnityEngine;

    /// <summary>Player가 처음 들어오면 조작을 알려 주고, 다시 나오지 않도록 월드 상태에 기록한다.</summary>
    [RequireComponent(typeof(Collider2D))]
    public sealed class ControlHintTrigger : MonoBehaviour
    {
        [Tooltip("맵 Scene 안에서 고유한 Id입니다. 저장 파일의 기록 키가 되므로 배포 후 바꾸지 않습니다.")]
        [SerializeField] private string _id;
        [SerializeField] private ControlHint _hint;

        // 시작 지점에서는 Player가 영역 안에 생긴 다음 프레임에 등록되므로, 들어온 순간이 아니라 안에 있는 동안 확인한다.
        private void OnTriggerStay2D(Collider2D other)
        {
            if (!Managers.Instance.Player.IsCurrentPlayer(other)) return;

            gameObject.SetActive(false);
            WorldState world = Managers.Instance.World;
            string key = MapRecordKey.ForMapObject(this, _id);
            if (world.HasRecord(key)) return;

            world.AddRecord(key);
            Managers.Instance.UI.InGameUI.ControlHints.Show(_hint);
        }

        private void Reset() => GetComponent<Collider2D>().isTrigger = true;
    }
}
