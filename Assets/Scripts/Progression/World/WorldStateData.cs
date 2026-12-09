namespace ProjectRE
{
    using System;
    using System.Collections.Generic;

    /// <summary>저장 파일에 기록하는 월드 상태 값 묶음.</summary>
    [Serializable]
    public class WorldStateData
    {
        public const int CurrentVersion = 1;

        public int Version = CurrentVersion;
        public List<string> Abilities = new();
        public List<string> Records = new();
        public string CheckpointScene;
        public string CheckpointEntryId;
    }
}
