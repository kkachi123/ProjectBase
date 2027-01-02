namespace ProjectRE
{
    using System;
    using UnityEngine;
    using UnityEngine.UI;

    /// <summary>일시정지 메뉴. 계속·Title로 버튼 입력을 알린다.</summary>
    public class PauseScreen : UIScreen
    {
        [SerializeField] private Button _continueButton;
        [SerializeField] private Button _titleButton;

        public event Action ContinueRequested;
        public event Action TitleRequested;

        private void Awake()
        {
            _continueButton.onClick.AddListener(() => ContinueRequested?.Invoke());
            _titleButton.onClick.AddListener(() => TitleRequested?.Invoke());
        }

        public override void OnEnter()
        {
            base.OnEnter();
            Select(_continueButton);
        }
    }
}
