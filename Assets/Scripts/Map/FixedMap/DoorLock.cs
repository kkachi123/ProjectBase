namespace ProjectRE
{
    using UnityEngine;

    /// <summary>문의 잠금. `MapDoor`가 이동 전에 통과를 요청하고, 막히면 소리와 안내 대사를 낸다. 통과 규칙은 구현 클래스가 정한다.</summary>
    public abstract class DoorLock : MonoBehaviour
    {
        [Tooltip("막혔을 때 재생할 안내 대사입니다.")]
        [SerializeField] private DialogueDataSO _lockedMessage;
        [Tooltip("막혔을 때 재생합니다.")]
        [SerializeField] private SoundCue _lockedSound;

        private readonly DialogueSequencePlayer _messagePlayer = new();

        public bool TryPass()
        {
            if (TryUnlock(Managers.Instance.World)) return true;

            Managers.Instance.Sound.Play(_lockedSound);
            _messagePlayer.RegisterDialogue(Managers.Instance.UI.InGameUI.Dialogue);
            _messagePlayer.Play(_lockedMessage);
            return false;
        }

        /// <summary>지금 지나갈 수 있으면 true. 처음 지나갈 때 여는 문은 여기서 개방을 기록한다.</summary>
        protected abstract bool TryUnlock(WorldState world);

        private void OnDisable() => _messagePlayer.UnregisterDialogue();
    }
}
