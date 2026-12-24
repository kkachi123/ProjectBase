namespace ProjectRE
{
    using UnityEngine;

    /// <summary>문의 잠금. `MapDoor`가 이동 전에 통과를 요청하고, 막히면 안내 대사를 재생한다. 통과 규칙은 구현 클래스가 정한다.</summary>
    public abstract class DoorLock : MonoBehaviour
    {
        [Tooltip("막혔을 때 재생할 안내 대사입니다.")]
        [SerializeField] private DialogueDataSO _lockedMessage;

        private readonly DialogueSequencePlayer _messagePlayer = new();

        public bool TryPass()
        {
            if (TryUnlock(Managers.Instance.World)) return true;

            _messagePlayer.RegisterDialogue(Managers.Instance.UI.InGameUI.Dialogue);
            _messagePlayer.Play(_lockedMessage);
            return false;
        }

        /// <summary>지금 지나갈 수 있으면 true. 처음 지나갈 때 여는 문은 여기서 개방을 기록한다.</summary>
        protected abstract bool TryUnlock(WorldState world);

        private void OnDisable() => _messagePlayer.UnregisterDialogue();
    }
}
