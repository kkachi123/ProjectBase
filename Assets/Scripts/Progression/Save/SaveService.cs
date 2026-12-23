namespace ProjectRE
{
    /// <summary>월드 상태가 바뀔 때마다 저장하고, 저장된 상태를 불러온다.</summary>
    public class SaveService
    {
        private readonly WorldState _world;
        private readonly ISaveStorage _storage;

        public SaveService(WorldState world, ISaveStorage storage)
        {
            _world = world;
            _storage = storage;
            _world.Changed += Save;
        }

        public bool IsEnabled { get; private set; } = true;

        /// <summary>저장 파일을 쓴 뒤 알린다.</summary>
        public event System.Action Saved;

        /// <summary>읽을 수 있고 현재 데이터 버전과 같은 저장이 있는지 확인한다.</summary>
        public bool HasSave => TryReadCurrent(out _);

        /// <summary>에디터 바로 Play처럼 이어하기 저장을 바꾸면 안 되는 실행에서 저장을 끈다.</summary>
        public void Disable() => IsEnabled = false;

        /// <summary>유효한 저장을 월드 상태에 적용한다. 없거나 버전이 다르면 false.</summary>
        public bool TryLoad()
        {
            if (!TryReadCurrent(out WorldStateData data))
                return false;

            _world.Apply(data);
            return true;
        }

        private void Save()
        {
            if (!IsEnabled) return;

            if (_storage.TryWrite(_world.ToData()))
                Saved?.Invoke();
        }

        private bool TryReadCurrent(out WorldStateData data) =>
            _storage.TryRead(out data) && data.Version == WorldStateData.CurrentVersion;
    }
}
