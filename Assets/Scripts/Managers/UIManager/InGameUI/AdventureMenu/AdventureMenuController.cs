namespace ProjectRE
{
    using UnityEngine;
    using UnityEngine.InputSystem;

    /// <summary>모험 화면을 여닫는 입력을 받아 강화 화면을 보여주고 닫는다.</summary>
    public sealed class AdventureMenuController : MonoBehaviour
    {
        [Tooltip("모험 화면을 열고, 열려 있으면 닫습니다.")]
        [SerializeField] private InputAction _toggleAction;
        [Tooltip("열려 있을 때만 닫습니다.")]
        [SerializeField] private InputAction _closeAction;
        [SerializeField] private UpgradeScreen _upgradeScreen;
        [SerializeField] private SoundCue _openSound;
        [SerializeField] private SoundCue _closeSound;

        private bool _isOpen;

        private void Awake()
        {
            _upgradeScreen.ShowCollected();
            _toggleAction.performed += _ => Toggle();
            _closeAction.performed += _ => { if (_isOpen) Close(); };
        }

        private void OnEnable()
        {
            _toggleAction.Enable();
            _closeAction.Enable();
        }

        private void OnDisable()
        {
            _toggleAction.Disable();
            _closeAction.Disable();
        }

        private void Toggle()
        {
            if (_isOpen) Close();
            else if (GameMenuGate.TryOpen()) Open();
        }

        private void Open()
        {
            _isOpen = true;
            _upgradeScreen.OnEnter();
            Managers.Instance.Sound.Play(_openSound);
        }

        private void Close()
        {
            _isOpen = false;
            _upgradeScreen.OnExit();
            Managers.Instance.Sound.Play(_closeSound);
            GameMenuGate.Close();
        }
    }
}
