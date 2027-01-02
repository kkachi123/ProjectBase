namespace ProjectRE
{
    using System;
    using TMPro;
    using UnityEngine;
    using UnityEngine.UI;

    /// <summary>얻은 강화 조각과 능력을 읽어 검, 보석, 능력 칸, 기사 뒤의 빛에 넘긴다.</summary>
    public class UpgradeScreen : UIScreen
    {
        [SerializeField] private TextMeshProUGUI _attackText;
        [SerializeField] private TextMeshProUGUI _maxHealthText;
        [SerializeField] private UpgradePieceView[] _pieces;
        [SerializeField] private AbilitySlotView[] _abilities;
        [SerializeField] private UpgradeAuraView _aura;
        [SerializeField] private Button _backButton;

        public event Action BackRequested;

        private void Awake()
        {
            _backButton.onClick.AddListener(() => BackRequested?.Invoke());
        }

        public override void OnEnter()
        {
            base.OnEnter();
            ShowStats();
            ShowProgress(revealNew: true);
            Select(_backButton);
        }

        /// <summary>Run을 시작할 때 이미 얻은 것을 연출 없이 채운다. 이후 늘어난 것만 새로 얻은 것으로 본다.</summary>
        public void ShowCollected() => ShowProgress(revealNew: false);

        // 수치는 Player에 실제 적용된 값을 보여준다.
        private void ShowStats()
        {
            PlayerController player = Managers.Instance.Player.CurrentPlayer;
            _attackText.text = $"공격력 +{player.GetComponent<AgentAttackBox2D>().DamageBonus:0}";
            _maxHealthText.text = $"최대 체력 {player.Health.MaxHealth:0}";
        }

        private void ShowProgress(bool revealNew)
        {
            WorldState world = Managers.Instance.World;
            int count = 0;
            int capacity = 0;
            foreach (UpgradePieceView piece in _pieces)
            {
                piece.Show(world.Upgrades, revealNew);
                count += piece.Count;
                capacity += piece.Capacity;
            }

            foreach (AbilitySlotView ability in _abilities)
                ability.Show(world, revealNew);

            _aura.Show((float)count / capacity, revealNew);
        }
    }
}
