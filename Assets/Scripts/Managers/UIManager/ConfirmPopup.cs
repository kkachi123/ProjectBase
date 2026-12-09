namespace ProjectRE
{
    using System;
    using UnityEngine;

    /// <summary>확인·취소 선택창. 확인하면 표시할 때 받은 동작을 실행한다.</summary>
    public class ConfirmPopup : MonoBehaviour
    {
        private Action _onConfirm;

        public void Show(Action onConfirm)
        {
            _onConfirm = onConfirm;
            gameObject.SetActive(true);
        }

        public void OnClickConfirmButton()
        {
            Action onConfirm = _onConfirm;
            Hide();
            onConfirm();
        }

        public void OnClickCancelButton() => Hide();

        private void Hide()
        {
            _onConfirm = null;
            gameObject.SetActive(false);
        }
    }
}
