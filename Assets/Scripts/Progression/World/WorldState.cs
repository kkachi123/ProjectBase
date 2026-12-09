namespace ProjectRE
{
    using System;
    using System.Collections.Generic;

    /// <summary>해금 능력·1회성 기록·마지막 체크포인트를 보관하고 변경을 알린다.</summary>
    public class WorldState : IAbilityQuery
    {
        private readonly HashSet<string> _abilities = new();
        private readonly HashSet<string> _records = new();

        /// <summary>상태가 바뀐 뒤 발행한다. 불러오기(Apply)에서는 발행하지 않는다.</summary>
        public event Action Changed;

        public string CheckpointScene { get; private set; }
        public string CheckpointEntryId { get; private set; }

        public bool HasAbility(string abilityId) => _abilities.Contains(abilityId);

        public bool IsUnlocked(AbilityDefinition ability) => HasAbility(ability.Id);

        public void UnlockAbility(string abilityId)
        {
            if (_abilities.Add(abilityId))
                Changed?.Invoke();
        }

        /// <summary>key는 `맵 Scene 이름/고유 Id` 형식이다.</summary>
        public bool HasRecord(string key) => _records.Contains(key);

        public void AddRecord(string key)
        {
            if (_records.Add(key))
                Changed?.Invoke();
        }

        public void SetCheckpoint(string sceneName, string entryId)
        {
            if (CheckpointScene == sceneName && CheckpointEntryId == entryId)
                return;

            CheckpointScene = sceneName;
            CheckpointEntryId = entryId;
            Changed?.Invoke();
        }

        /// <summary>새 게임용 초기화. 변경을 알려 저장 파일도 빈 상태로 덮어쓴다.</summary>
        public void Reset()
        {
            Clear();
            Changed?.Invoke();
        }

        public WorldStateData ToData() => new()
        {
            Abilities = new List<string>(_abilities),
            Records = new List<string>(_records),
            CheckpointScene = CheckpointScene,
            CheckpointEntryId = CheckpointEntryId,
        };

        public void Apply(WorldStateData data)
        {
            Clear();
            _abilities.UnionWith(data.Abilities);
            _records.UnionWith(data.Records);
            CheckpointScene = data.CheckpointScene;
            CheckpointEntryId = data.CheckpointEntryId;
        }

        private void Clear()
        {
            _abilities.Clear();
            _records.Clear();
            CheckpointScene = null;
            CheckpointEntryId = null;
        }
    }
}
