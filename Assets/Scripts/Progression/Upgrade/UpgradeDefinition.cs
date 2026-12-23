namespace ProjectRE
{
    using UnityEngine;

    /// <summary>강화 조각 한 종류의 Id·표시 이름과 하나당 능력치 보너스.</summary>
    [CreateAssetMenu(menuName = "ProjectRE/Progression/Upgrade Definition")]
    public class UpgradeDefinition : ScriptableObject
    {
        [Tooltip("저장 파일의 획득 기록 값입니다. 배포 후 바꾸지 않습니다.")]
        [SerializeField] private string _id;
        [SerializeField] private string _displayName;
        [Tooltip("하나를 얻을 때마다 Player 근접 공격 피해에 더하는 값입니다.")]
        [SerializeField, Min(0f)] private float _attackBonus;
        [Tooltip("하나를 얻을 때마다 Player 최대 체력에 더하는 값입니다.")]
        [SerializeField, Min(0f)] private float _maxHealthBonus;

        public string Id => _id;
        public string DisplayName => _displayName;
        public float AttackBonus => _attackBonus;
        public float MaxHealthBonus => _maxHealthBonus;
    }
}
