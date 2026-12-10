namespace ProjectRE
{
    using UnityEngine;

    /// <summary>
    /// 한 번만 얻는 맵 오브젝트. 기록 키는 `맵 Scene 이름/_id`이며, 이미 얻었으면 시작 시 꺼진다.
    /// 현재 Player가 닿으면 월드 상태에 기록하고 구현 클래스의 획득 처리를 호출한다.
    /// </summary>
    [RequireComponent(typeof(Collider2D))]
    public abstract class OneTimePickup : MonoBehaviour
    {
        [Tooltip("맵 Scene 안에서 고유한 Id입니다. 저장 파일의 기록 키가 되므로 배포 후 바꾸지 않습니다.")]
        [SerializeField] private string _id;
        [SerializeField] private SoundCue _pickupSound;

        private string RecordKey => MapRecordKey.ForMapObject(this, _id);

        private void Start()
        {
            // 맵 Scene을 Run 없이 그대로 Play하면 Managers가 없다.
            if (Managers.Instance == null) return;

            if (Managers.Instance.World.HasRecord(RecordKey))
                gameObject.SetActive(false);
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            if (Managers.Instance == null || !Managers.Instance.Player.IsCurrentPlayer(other)) return;

            WorldState world = Managers.Instance.World;
            world.AddRecord(RecordKey);
            OnPickedUp(world);
            Managers.Instance.Notifications.Post(NotificationMessage);
            Managers.Instance.Sound.Play(_pickupSound);
            gameObject.SetActive(false);
        }

        protected abstract void OnPickedUp(WorldState world);

        /// <summary>획득했을 때 화면에 띄울 알림 문구.</summary>
        protected abstract string NotificationMessage { get; }

        private void Reset() => GetComponent<Collider2D>().isTrigger = true;
    }
}
