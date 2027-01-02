namespace ProjectRE
{
    using UnityEngine;

    /// <summary>아직 얻을 수 없는 획득물에 상호작용하면 이유를 알린다. Interact 레이어의 Trigger Collider가 필요하다.</summary>
    [RequireComponent(typeof(Collider2D))]
    public sealed class SealedPickupNotice : MonoBehaviour, IInteractable
    {
        [SerializeField, Tooltip("화면에 띄울 알림 문구입니다.")]
        private string _message;
        [SerializeField] private SoundCue _sound;
        [SerializeField, Min(0f), Tooltip("한 번 알린 뒤 다시 알릴 때까지의 시간(초)입니다. 알림은 차례로 쌓이므로 화면에 떠 있는 시간에 맞춥니다.")]
        private float _repeatDelay = 2f;

        private float _nextNoticeTime;

        public string ActionName => "살펴보기";

        public void Interact()
        {
            if (Time.time < _nextNoticeTime) return;

            _nextNoticeTime = Time.time + _repeatDelay;
            Managers.Instance.Sound.Play(_sound);
            Managers.Instance.Notifications.Post(_message);
        }

        private void Reset()
        {
            GetComponent<Collider2D>().isTrigger = true;
            gameObject.layer = LayerMask.NameToLayer(LayerNames.Interact);
        }
    }
}
