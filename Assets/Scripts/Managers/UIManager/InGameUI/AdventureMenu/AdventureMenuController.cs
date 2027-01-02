namespace ProjectRE
{
    using UnityEngine;
    using UnityEngine.InputSystem;

    /// <summary>모험 화면을 여닫고 기사와 지도를 오가는 입력을 받는다.</summary>
    public sealed class AdventureMenuController : MonoBehaviour
    {
        [Tooltip("모험 화면을 열고, 열려 있으면 닫습니다.")]
        [SerializeField] private InputAction _toggleAction;
        [Tooltip("열려 있을 때만 닫습니다.")]
        [SerializeField] private InputAction _closeAction;
        [Tooltip("열려 있을 때만 기사와 지도를 바꿉니다.")]
        [SerializeField] private InputAction _pageAction;
        [SerializeField] private UpgradeScreen _upgradeScreen;
        [SerializeField] private MapScreen _mapScreen;
        [SerializeField] private SoundCue _openSound;
        [SerializeField] private SoundCue _closeSound;
        [SerializeField] private SoundCue _pageSound;

        // 마지막에 본 쪽. 다시 열면 이 쪽부터 보여 준다.
        private UIScreen _page;
        private bool _isOpen;

        private void Awake()
        {
            _page = _upgradeScreen;
            _upgradeScreen.ShowCollected();
            _toggleAction.performed += _ => Toggle();
            _closeAction.performed += _ => { if (_isOpen) Close(); };
            _pageAction.performed += _ => { if (_isOpen) TurnPage(); };
        }

        private void OnEnable()
        {
            _toggleAction.Enable();
            _closeAction.Enable();
            _pageAction.Enable();
        }

        private void OnDisable()
        {
            _toggleAction.Disable();
            _closeAction.Disable();
            _pageAction.Disable();
        }

        private void Toggle()
        {
            if (_isOpen) Close();
            else if (GameMenuGate.TryOpen()) Open();
        }

        private void Open()
        {
            _isOpen = true;
            _page.OnEnter();
            Managers.Instance.Sound.Play(_openSound);
        }

        private void Close()
        {
            _isOpen = false;
            _page.OnExit();
            Managers.Instance.Sound.Play(_closeSound);
            GameMenuGate.Close();
        }

        private void TurnPage()
        {
            _page.OnExit();
            _page = _page == _upgradeScreen ? _mapScreen : _upgradeScreen;
            _page.OnEnter();
            Managers.Instance.Sound.Play(_pageSound);
        }
    }
}
