namespace ProjectRE
{
    using UnityEngine;

    /// <summary>지키는 적이 모두 쓰러지면 월드 상태에 기록한다. 일부만 쓰러뜨리고 맵을 떠나면 처음부터 다시 쓰러뜨려야 한다.</summary>
    public sealed class GuardDefeatRecord : MonoBehaviour
    {
        [Tooltip("맵 Scene 안에서 고유한 Id입니다. 저장 파일의 기록 키가 되므로 배포 후 바꾸지 않습니다.")]
        [SerializeField] private string _id;
        [Tooltip("같은 맵에 놓은 지키는 적입니다. 모두 쓰러뜨려야 기록합니다.")]
        [SerializeField] private Health[] _guards;

        private int _remaining;

        public string RecordKey => MapRecordKey.ForMapObject(this, _id);

        private void Start()
        {
            _remaining = _guards.Length;
            foreach (Health guard in _guards) guard.Died += OnGuardDied;
        }

        private void OnGuardDied()
        {
            _remaining--;
            if (_remaining == 0) Managers.Instance.World.AddRecord(RecordKey);
        }
    }
}
