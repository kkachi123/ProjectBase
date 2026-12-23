namespace ProjectRE
{
    using System;
    using TMPro;
    using UnityEngine;
    using UnityEngine.UI;

    /// <summary>강화 조각으로 오른 공격력 보너스와 최대 체력을 보여준다.</summary>
    public class UpgradeScreen : UIScreen
    {
        [SerializeField] private TextMeshProUGUI _attackText;
        [SerializeField] private TextMeshProUGUI _maxHealthText;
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

        // 수치는 Player에 실제 적용된 값을 보여준다.
        private void Refresh()
        {
            PlayerController player = Managers.Instance.Player.CurrentPlayer;
            _attackText.text = $"+{player.GetComponent<AgentMeleeHitHandler2D>().DamageBonus:0}";
            _maxHealthText.text = $"{player.Health.MaxHealth:0}";
        }
    }
}
