namespace ProjectRE
{
    using System;
    using UnityEngine;
    using UnityEngine.EventSystems;
    using UnityEngine.UI;

    /// <summary>확인·취소 선택창. 선택에 맞춰 표시할 때 받은 동작을 실행한다.</summary>
    public class ConfirmPopup : MonoBehaviour
    {
        [SerializeField] private Button _confirmButton;
        [SerializeField] private Button _cancelButton;

        private Action _onConfirm;
        private Action _onCancel;

        private void Awake()
        {
            _confirmButton.onClick.AddListener(() => Close(_onConfirm));
            _cancelButton.onClick.AddListener(() => Close(_onCancel));
        }

        // 되돌리기 어려운 확인을 실수로 고르지 않도록 취소를 먼저 선택한다.
        public void Show(Action onConfirm, Action onCancel)
        {
            _onConfirm = onConfirm;
            _onCancel = onCancel;
            gameObject.SetActive(true);
            EventSystem.current.SetSelectedGameObject(_cancelButton.gameObject);
        }

        private void Close(Action selected)
        {
            _onConfirm = null;
            _onCancel = null;
            gameObject.SetActive(false);
            selected();
        }
    }
}
