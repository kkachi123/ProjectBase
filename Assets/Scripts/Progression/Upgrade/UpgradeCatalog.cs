namespace ProjectRE
{
    using System.Collections.Generic;
    using UnityEngine;

    /// <summary>저장된 조각 Id로 강화 조각 정의를 찾는 목록.</summary>
    [CreateAssetMenu(menuName = "ProjectRE/Progression/Upgrade Catalog")]
    public class UpgradeCatalog : ScriptableObject
    {
        [SerializeField] private List<UpgradeDefinition> _upgrades = new();

        public UpgradeDefinition Find(string id) => _upgrades.Find(definition => definition.Id == id);
    }
}
