namespace ProjectRE
{
    /// <summary>월드 상태 데이터의 저장 위치 계약.</summary>
    public interface ISaveStorage
    {
        bool Exists { get; }

        /// <summary>저장이 없거나 읽을 수 없으면 false.</summary>
        bool TryRead(out WorldStateData data);
        void Write(WorldStateData data);
        void Delete();
    }
}
