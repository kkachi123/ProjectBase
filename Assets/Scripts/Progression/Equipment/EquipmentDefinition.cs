namespace ProjectRE
{
    using UnityEngine;

    /// <summary>장비 하나의 Id·슬롯·표시 이름·아이콘과 능력치 보너스.</summary>
    [CreateAssetMenu(menuName = "ProjectRE/Progression/Equipment Definition")]
    public class EquipmentDefinition : ScriptableObject
    {
        [Tooltip("저장 파일의 장착 기록 키입니다. 배포 후 바꾸지 않습니다.")]
        [SerializeField] private string _id;
        [SerializeField] private EquipmentSlot _slot;
        [SerializeField] private string _displayName;
        [Tooltip("장비 화면 칸에 표시하는 아이콘입니다.")]
        [SerializeField] private Sprite _icon;
        [Tooltip("Player 근접 공격 피해에 더하는 값입니다.")]
        [SerializeField, Min(0f)] private float _attackBonus;
        [Tooltip("Player 최대 체력에 더하는 값입니다.")]
        [SerializeField, Min(0f)] private float _maxHealthBonus;

        public string Id => _id;
        public EquipmentSlot Slot => _slot;
        public string DisplayName => _displayName;
        public Sprite Icon => _icon;
        public float AttackBonus => _attackBonus;
        public float MaxHealthBonus => _maxHealthBonus;
    }
}
