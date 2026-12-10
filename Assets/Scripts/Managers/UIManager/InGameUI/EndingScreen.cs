namespace ProjectRE
{
    using System;
    using UnityEngine;
    using UnityEngine.UI;

    /// <summary>보스 처치 후 엔딩 화면. Title로 버튼 입력을 받은 동작으로 넘긴다.</summary>
    public class EndingScreen : UIScreen
    {
        [SerializeField] private Button _titleButton;
        [SerializeField] private SoundCue _bgm;

        private Action _onTitle;

        private void Awake()
        {
            _titleButton.onClick.AddListener(() => _onTitle());
        }

        public void Show(Action onTitle)
        {
            _onTitle = onTitle;
            OnEnter();
            Managers.Instance.Player.Input.SetInputBlocked(true);
            Managers.Instance.Sound.PlayBgm(_bgm);
            Select(_titleButton);
        }
    }
}
