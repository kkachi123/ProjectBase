namespace ProjectRE
{
    /// <summary>월드 상태 데이터의 저장 위치 계약.</summary>
    public interface ISaveStorage
    {
        /// <summary>저장이 없거나 읽을 수 없으면 false.</summary>
        bool TryRead(out WorldStateData data);
        /// <summary>쓰지 못하면 false. 이전 저장은 그대로 남는다.</summary>
        bool TryWrite(WorldStateData data);
    }
}
