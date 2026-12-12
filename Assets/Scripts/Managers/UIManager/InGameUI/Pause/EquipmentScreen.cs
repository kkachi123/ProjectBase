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
        [SerializeField] private Image _weaponIcon;
        [SerializeField] private TextMeshProUGUI _armorText;
        [SerializeField] private Image _armorIcon;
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
            EquipmentDefinition weapon = null;
            EquipmentDefinition armor = null;
            foreach (string id in Managers.Instance.World.Equipment)
            {
                EquipmentDefinition definition = _catalog.Find(id);
                switch (definition.Slot)
                {
                    case EquipmentSlot.Weapon: weapon = definition; break;
                    case EquipmentSlot.Armor: armor = definition; break;
                }
            }

            ShowSlot(weapon, _weaponText, _weaponIcon);
            ShowSlot(armor, _armorText, _armorIcon);

            // 수치는 Player에 실제 적용된 값을 보여준다.
            PlayerController player = Managers.Instance.Player.CurrentPlayer;
            float attackBonus = player.GetComponent<AgentMeleeHitHandler2D>().DamageBonus;
            _statsText.text = $"공격력 보너스 +{attackBonus:0}\n최대 체력 {player.Health.MaxHealth:0}";
        }

        // 빈 칸은 아이콘을 끄고 "없음"만 보여준다.
        private static void ShowSlot(EquipmentDefinition definition, TextMeshProUGUI nameText, Image icon)
        {
            nameText.text = definition != null ? definition.DisplayName : EmptySlot;
            icon.enabled = definition != null;
            if (definition != null) icon.sprite = definition.Icon;
        }
    }
}
