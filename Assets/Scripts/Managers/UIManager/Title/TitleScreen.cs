namespace ProjectRE
{
    using UnityEngine;
    using UnityEngine.UI;

    /// <summary>Title 메뉴. 이어하기·새 게임·종료 버튼을 처리한다.</summary>
    public class TitleScreen : UIScreen
    {
        [SerializeField] private Button _continueButton;
        [SerializeField] private Button _newGameButton;
        [SerializeField] private Button _quitButton;
        [SerializeField] private ConfirmPopup _newGameConfirm;

        private void Awake()
        {
            _continueButton.onClick.AddListener(OnContinue);
            _newGameButton.onClick.AddListener(OnNewGame);
            _quitButton.onClick.AddListener(OnQuit);
        }

        // 유효한 저장이 있을 때만 이어하기를 보이고, 보이는 첫 버튼을 선택한다.
        private void Start()
        {
            bool hasSave = Managers.Instance.Save.HasSave;
            _continueButton.gameObject.SetActive(hasSave);
            Select(hasSave ? _continueButton : _newGameButton);
        }

        private void OnContinue() => Managers.Instance.GameStart.Continue();

        // 저장이 있으면 덮어쓰기를 확인한다.
        private void OnNewGame()
        {
            Managers managers = Managers.Instance;
            if (managers.Save.HasSave)
                _newGameConfirm.Show(managers.GameStart.StartNewGame, () => Select(_newGameButton));
            else
                managers.GameStart.StartNewGame();
        }

        private void OnQuit()
        {
#if UNITY_EDITOR
            UnityEditor.EditorApplication.ExitPlaymode();
#else
            Application.Quit();
#endif
        }
    }
}
