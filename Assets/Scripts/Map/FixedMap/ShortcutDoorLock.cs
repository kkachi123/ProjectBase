namespace ProjectRE
{
    using UnityEngine;

    /// <summary>
    /// 한쪽에서만 열 수 있는 지름길 문. 두 맵의 문이 같은 `_shortcutId`로 개방 기록을 공유한다.
    /// 여는 쪽은 처음 통과할 때 개방을 기록하고, 잠긴 쪽은 개방 전이면 안내 대사를 재생하고 막는다.
    /// </summary>
    public class ShortcutDoorLock : DoorLock
    {
        [Tooltip("두 맵의 지름길 문이 공유하는 Id입니다. 저장 파일의 기록 키가 되므로 배포 후 바꾸지 않습니다.")]
        [SerializeField] private string _shortcutId;
        [SerializeField] private bool _canOpenFromHere;
        [SerializeField] private DialogueDataSO _lockedMessage;

        private readonly DialogueSequencePlayer _messagePlayer = new();

        private string RecordKey => MapRecordKey.ForShortcut(_shortcutId);

        public bool IsOpen(WorldState world) => world.HasRecord(RecordKey);

        public override bool TryPass()
        {
            WorldState world = Managers.Instance.World;
            if (IsOpen(world)) return true;

            if (_canOpenFromHere)
            {
                world.AddRecord(RecordKey);
                return true;
            }

            _messagePlayer.RegisterDialogue(Managers.Instance.UI.InGameUI.Dialogue);
            _messagePlayer.Play(_lockedMessage);
            return false;
        }

        private void OnDisable() => _messagePlayer.UnregisterDialogue();
    }
}
