namespace ProjectRE
{
    using UnityEngine;

    /// <summary>한쪽에서만 처음 열 수 있는 지름길의 잠금. 두 맵의 문이 같은 `_shortcutId`로 개방 기록을 공유한다.</summary>
    public sealed class ShortcutDoorLock : DoorLock
    {
        [Tooltip("두 맵의 지름길 문이 공유하는 Id입니다. 저장 파일의 기록 키가 되므로 배포 후 바꾸지 않습니다.")]
        [SerializeField] private string _shortcutId;
        [Tooltip("이쪽에서 처음 열 수 있으면 켭니다.")]
        [SerializeField] private bool _canOpenFromHere;
        [Tooltip("처음 열 때 재생합니다.")]
        [SerializeField] private SoundCue _openSound;

        private string RecordKey => MapRecordKey.ForShortcut(_shortcutId);

        public bool IsOpen(WorldState world) => world.HasRecord(RecordKey);

        protected override bool TryUnlock(WorldState world)
        {
            if (IsOpen(world)) return true;
            if (!_canOpenFromHere) return false;

            world.AddRecord(RecordKey);
            Managers.Instance.Sound.Play(_openSound);
            return true;
        }
    }
}
