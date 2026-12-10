namespace ProjectRE
{
    using System;
    using TMPro;
    using UnityEngine;
    using UnityEngine.UI;

    /// <summary>장착 장비와 현재 적용된 공격력 보너스·최대 체력을 보여준다.</summary>
    public class EquipmentScreen : UIScreen
    {
        private const string EmptySlot = "없음";

        [SerializeField] private EquipmentCatalog _catalog;
        [SerializeField] private TextMeshProUGUI _weaponText;
        [SerializeField] private TextMeshProUGUI _armorText;
        [SerializeField] private TextMeshProUGUI _statsText;
        [SerializeField] private Button _backButton;

        public event Action BackRequested;

        private void Awake()
        {
            _backButton.onClick.AddListener(() => BackRequested?.Invoke());
        }

        public override void OnEnter()
        {
            base.OnEnter();
            Refresh();
            Select(_backButton);
        }

        private void Refresh()
        {
            string weapon = EmptySlot;
            string armor = EmptySlot;
            foreach (string id in Managers.Instance.World.Equipment)
            {
                EquipmentDefinition definition = _catalog.Find(id);
                switch (definition.Slot)
                {
                    case EquipmentSlot.Weapon: weapon = definition.DisplayName; break;
                    case EquipmentSlot.Armor: armor = definition.DisplayName; break;
                }
            }

            // 수치는 Player에 실제 적용된 값을 보여준다.
            PlayerController player = Managers.Instance.Player.CurrentPlayer;
            float attackBonus = player.GetComponent<AgentMeleeHitHandler2D>().DamageBonus;
            _weaponText.text = $"무기: {weapon}";
            _armorText.text = $"방어구: {armor}";
            _statsText.text = $"공격력 보너스 +{attackBonus:0}\n최대 체력 {player.Health.MaxHealth:0}";
        }
    }
}
