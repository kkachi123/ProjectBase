namespace ProjectRE
{
    using System;
    using System.Collections.Generic;

    /// <summary>해금 능력·1회성 기록·강화 조각·마지막 체크포인트를 보관하고 변경을 알린다.</summary>
    public class WorldState : IAbilityQuery
    {
        private readonly HashSet<string> _abilities = new();
        private readonly HashSet<string> _records = new();
        private readonly List<string> _upgrades = new();
        private bool _isChangingTogether;

        /// <summary>상태가 바뀐 뒤 발행한다. 불러오기(Apply)에서는 발행하지 않는다.</summary>
        public event Action Changed;

        public string CheckpointScene { get; private set; }
        public string CheckpointEntryId { get; private set; }
        /// <summary>얻은 강화 조각 Id 목록. 같은 조각을 여러 개 얻으면 그 수만큼 들어 있다.</summary>
        public IReadOnlyList<string> Upgrades => _upgrades;

        public bool HasAbility(string abilityId) => _abilities.Contains(abilityId);

        public bool IsUnlocked(AbilityDefinition ability) => HasAbility(ability.Id);

        public void UnlockAbility(string abilityId)
        {
            if (_abilities.Add(abilityId))
                NotifyChanged();
        }

        /// <summary>key는 `MapRecordKey`로 만든다.</summary>
        public bool HasRecord(string key) => _records.Contains(key);

        public void AddRecord(string key)
        {
            if (_records.Add(key))
                NotifyChanged();
        }

        /// <summary>얻은 강화 조각을 목록에 더한다. 같은 조각도 얻을 때마다 더한다.</summary>
        public void AddUpgrade(string upgradeId)
        {
            _upgrades.Add(upgradeId);
            NotifyChanged();
        }

        public void SetCheckpoint(string sceneName, string entryId)
        {
            if (CheckpointScene == sceneName && CheckpointEntryId == entryId)
                return;

            CheckpointScene = sceneName;
            CheckpointEntryId = entryId;
            NotifyChanged();
        }

        /// <summary>함께 저장돼야 하는 변경을 묶는다. 안에서 여러 값이 바뀌어도 끝난 뒤 한 번만 알린다.</summary>
        public void ChangeTogether(Action change)
        {
            _isChangingTogether = true;
            change();
            _isChangingTogether = false;
            Changed?.Invoke();
        }

        /// <summary>새 게임용 초기화. 변경을 알려 저장 파일도 빈 상태로 덮어쓴다.</summary>
        public void Reset()
        {
            Clear();
            NotifyChanged();
        }

        public WorldStateData ToData() => new()
        {
            Abilities = new List<string>(_abilities),
            Records = new List<string>(_records),
            Upgrades = new List<string>(_upgrades),
            CheckpointScene = CheckpointScene,
            CheckpointEntryId = CheckpointEntryId,
        };

        public void Apply(WorldStateData data)
        {
            Clear();
            _abilities.UnionWith(data.Abilities);
            _records.UnionWith(data.Records);
            _upgrades.AddRange(data.Upgrades);
            CheckpointScene = data.CheckpointScene;
            CheckpointEntryId = data.CheckpointEntryId;
        }

        private void NotifyChanged()
        {
            if (!_isChangingTogether)
                Changed?.Invoke();
        }

        private void Clear()
        {
            _abilities.Clear();
            _records.Clear();
            _upgrades.Clear();
            CheckpointScene = null;
            CheckpointEntryId = null;
        }
    }
}
