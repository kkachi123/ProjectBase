namespace ProjectRE
{
    using UnityEngine;
    using UnityEngine.InputSystem;

    /// <summary>Esc 입력으로 일시정지를 열고 닫으며 일시정지 화면 스택을 관리한다.</summary>
    public class PauseController : MonoBehaviour
    {
        [SerializeField] private InputAction _pauseAction;
        [Tooltip("일시정지 동안 게임 화면을 어둡게 가리는 배경입니다.")]
        [SerializeField] private GameObject _background;
        [SerializeField] private PauseScreen _pauseScreen;
        [SerializeField] private UpgradeScreen _upgradeScreen;
        [SerializeField] private SoundCue _openSound;
        [Tooltip("Esc로 화면을 하나 닫거나 게임을 재개할 때 재생합니다.")]
        [SerializeField] private SoundCue _backSound;

        private readonly UIScreenNavigator _navigator = new();

        public bool IsOpen { get; private set; }

        private void Awake()
        {
            _navigator.Register(_pauseScreen);
            _navigator.Register(_upgradeScreen);
            _background.SetActive(false);
            _upgradeScreen.ShowCollected();

            _pauseAction.performed += _ => OnPausePressed();
            _pauseScreen.ContinueRequested += Resume;
            _pauseScreen.UpgradeRequested += _navigator.Push<UpgradeScreen>;
            _pauseScreen.TitleRequested += ReturnToTitle;
            _upgradeScreen.BackRequested += _navigator.Pop;
        }

        private void OnEnable() => _pauseAction.Enable();
        private void OnDisable() => _pauseAction.Disable();

        // 열려 있으면 위 화면부터 닫고, 마지막 화면이면 게임을 재개한다.
        private void OnPausePressed()
        {
            if (IsOpen)
            {
                // 버튼으로 닫을 때는 버튼 효과음이 나므로 Esc로 닫을 때만 낸다.
                Managers.Instance.Sound.Play(_backSound);
                if (_navigator.Count > 1) _navigator.Pop();
                else Resume();
                return;
            }

            if (CanOpen()) Open();
        }

        // 플레이 중이고 이동·사망 중이 아닐 때만 연다. 대화나 카메라 연출이 입력을 막은 동안 열면 재개할 때 그 입력까지 풀린다.
        private static bool CanOpen()
        {
            Managers managers = Managers.Instance;
            AdventureRunManager run = managers.AdventureRun;
            PlayerController player = managers.Player.CurrentPlayer;
            return run.State == AdventureRunManager.RunState.Playing
                && !run.IsTraveling
                && managers.Game.State == GameManager.GameState.Playing
                && player != null
                && !managers.Player.Input.IsInputBlocked
                && !player.Health.IsDead.Value;
        }

        private void Open()
        {
            IsOpen = true;
            Managers.Instance.Game.Pause();
            Managers.Instance.Player.Input.SetInputBlocked(true);
            _background.SetActive(true);
            _navigator.Push<PauseScreen>();
            Managers.Instance.Sound.Play(_openSound);
        }

        private void Resume()
        {
            Close();
            Managers.Instance.Player.Input.SetInputBlocked(false);
        }

        // Run을 정리하고 Title로 간다. 진행은 이미 변경 때마다 저장돼 있어 따로 저장하지 않는다.
        private void ReturnToTitle()
        {
            Close();
            Managers.Instance.AdventureRun.ClearRun();
            Managers.Instance.SceneFlow.GoToTitle();
        }

        private void Close()
        {
            IsOpen = false;
            _navigator.Clear();
            _background.SetActive(false);
            Managers.Instance.Game.Resume();
        }
    }
}
