namespace ProjectRE
{
    using System;
    using UnityEngine;
    using UnityEngine.UI;

    /// <summary>일시정지 메뉴. 계속·장비·Title로 버튼 입력을 알린다.</summary>
    public class PauseScreen : UIScreen
    {
        [SerializeField] private Button _continueButton;
        [SerializeField] private Button _equipmentButton;
        [SerializeField] private Button _titleButton;

        public event Action ContinueRequested;
        public event Action EquipmentRequested;
        public event Action TitleRequested;

        private void Awake()
        {
            _continueButton.onClick.AddListener(() => ContinueRequested?.Invoke());
            _equipmentButton.onClick.AddListener(() => EquipmentRequested?.Invoke());
            _titleButton.onClick.AddListener(() => TitleRequested?.Invoke());
        }

        public override void OnEnter()
        {
            base.OnEnter();
            Select(_continueButton);
        }

        // 장비 화면에서 돌아오면 장비 버튼을 다시 선택한다.
        public override void OnResume()
        {
            base.OnResume();
            Select(_equipmentButton);
        }
    }
}
