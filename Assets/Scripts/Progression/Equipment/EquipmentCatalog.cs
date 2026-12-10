namespace ProjectRE
{
    using System.Collections.Generic;
    using UnityEngine;

    /// <summary>저장된 장비 Id로 장비 정의를 찾는 목록.</summary>
    [CreateAssetMenu(menuName = "ProjectRE/Progression/Equipment Catalog")]
    public class EquipmentCatalog : ScriptableObject
    {
        [SerializeField] private List<EquipmentDefinition> _equipment = new();

        public EquipmentDefinition Find(string id) => _equipment.Find(definition => definition.Id == id);
    }
}
