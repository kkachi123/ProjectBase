namespace ProjectRE
{
    using UnityEngine;

    public class TitleScreen : UIScreen
    {
        [SerializeField] private GameObject _continueButton;
        [SerializeField] private ConfirmPopup _newGameConfirm;

        // 유효한 저장이 있을 때만 이어하기를 보인다.
        private void Start() => _continueButton.SetActive(Managers.Instance.Save.HasSave);

        // 새 게임. 저장이 있으면 덮어쓰기를 확인한다.
        public void OnClickStartButton()
        {
            Managers managers = Managers.Instance;
            if (managers.Save.HasSave)
                _newGameConfirm.Show(managers.GameStart.StartNewGame);
            else
                managers.GameStart.StartNewGame();
        }

        public void OnClickContinueButton() => Managers.Instance.GameStart.Continue();

        public void OnClickQuitButton()
        {
            Application.Quit();
        }
    }
}
