namespace ProjectRE
{
    using System;
    using UnityEngine;
    using UnityEngine.UI;

    /// <summary>일시정지 메뉴. 계속·강화·Title로 버튼 입력을 알린다.</summary>
    public class PauseScreen : UIScreen
    {
        [SerializeField] private Button _continueButton;
        [SerializeField] private Button _upgradeButton;
        [SerializeField] private Button _titleButton;

        public event Action ContinueRequested;
        public event Action UpgradeRequested;
        public event Action TitleRequested;

        private void Awake()
        {
            _continueButton.onClick.AddListener(() => ContinueRequested?.Invoke());
            _upgradeButton.onClick.AddListener(() => UpgradeRequested?.Invoke());
            _titleButton.onClick.AddListener(() => TitleRequested?.Invoke());
        }

        public override void OnEnter()
        {
            base.OnEnter();
            Select(_continueButton);
        }

        // 강화 화면에서 돌아오면 강화 버튼을 다시 선택한다.
        public override void OnResume()
        {
            base.OnResume();
            Select(_upgradeButton);
        }
    }
}
