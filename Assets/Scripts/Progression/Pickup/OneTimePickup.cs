namespace ProjectRE
{
    using System.Collections;
    using UnityEngine;

    /// <summary>
    /// 한 번만 얻는 맵 오브젝트. 기록 키는 `맵 Scene 이름/_id`이며, 이미 얻었으면 시작 시 꺼진다.
    /// 상호작용하면 월드 상태에 기록하고 구현 클래스의 획득 처리를 호출한 뒤, 여는 애니메이션을 보여 주고 알림과 함께 사라진다.
    /// Interact 레이어의 Trigger Collider가 필요하다.
    /// </summary>
    [RequireComponent(typeof(Collider2D))]
    public abstract class OneTimePickup : MonoBehaviour, IInteractable
    {
        private static readonly int OpenTrigger = Animator.StringToHash("Open");

        [Tooltip("맵 Scene 안에서 고유한 Id입니다. 저장 파일의 기록 키가 되므로 배포 후 바꾸지 않습니다.")]
        [SerializeField] private string _id;
        [SerializeField] private SoundCue _pickupSound;
        [Tooltip("여는 애니메이션(Open 트리거)을 재생할 표시 오브젝트의 Animator입니다.")]
        [SerializeField] private Animator _animator;
        [Tooltip("연 뒤 획득 알림을 띄우고 사라지기까지 기다리는 시간(초)입니다.")]
        [SerializeField] private float _revealDelay = 0.6f;

        private Collider2D _collider;

        /// <summary>이미 얻었는지 여부. 꺼져 있을 때도 확인할 수 있다.</summary>
        public bool IsTaken => Managers.Instance.World.HasRecord(RecordKey);

        private string RecordKey => MapRecordKey.ForMapObject(this, _id);

        private void Awake() => _collider = GetComponent<Collider2D>();

        private void Start()
        {
            if (IsTaken)
                gameObject.SetActive(false);
        }

        public string ActionName => "얻기";

        public void Interact()
        {
            // 여는 도중에 맵을 떠나도 획득이 남도록 먼저 처리하고, 하나만 저장되지 않도록 묶는다.
            WorldState world = Managers.Instance.World;
            world.ChangeTogether(() =>
            {
                world.AddRecord(RecordKey);
                OnPickedUp(world);
            });
            Managers.Instance.Sound.Play(_pickupSound);

            _collider.enabled = false;
            _animator.SetTrigger(OpenTrigger);
            StartCoroutine(RevealAndHide());
        }

        private IEnumerator RevealAndHide()
        {
            yield return new WaitForSeconds(_revealDelay);
            Managers.Instance.Notifications.Post(NotificationMessage);
            gameObject.SetActive(false);
        }

        protected abstract void OnPickedUp(WorldState world);

        /// <summary>획득했을 때 화면에 띄울 알림 문구.</summary>
        protected abstract string NotificationMessage { get; }

        private void Reset()
        {
            GetComponent<Collider2D>().isTrigger = true;
            gameObject.layer = LayerMask.NameToLayer(LayerNames.Interact);
            _animator = GetComponentInChildren<Animator>();
        }
    }
}
