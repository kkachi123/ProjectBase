namespace ProjectRE
{
    using UnityEngine;

    public class InGameUI : MonoBehaviour
    {
        [SerializeField] private GameObject _hud;
        [SerializeField] private UIDialogueController _dialogue;
        [SerializeField] private EndingScreen _ending;
        [SerializeField] private BossHealthBar _bossHealthBar;
        [SerializeField] private ControlHintView _controlHints;

        public UIDialogueController Dialogue => _dialogue;
        public EndingScreen Ending => _ending;
        public BossHealthBar BossHealthBar => _bossHealthBar;
        public ControlHintView ControlHints => _controlHints;

        private void Awake()
        {
            Managers.Instance.UI.Register(this);
        }

        private void OnDestroy()
        {
            Managers.Instance.UI.Unregister();
        }

        public void SetHUDActive(bool active) => _hud.SetActive(active);
    }
}
