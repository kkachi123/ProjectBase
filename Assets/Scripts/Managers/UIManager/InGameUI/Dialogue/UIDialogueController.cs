namespace ProjectRE
{
    using System;
    using System.Collections;
    using UnityEngine;
    using UnityEngine.InputSystem;
    using TMPro;

    public class UIDialogueController : MonoBehaviour
    {
        [SerializeField] private GameObject _panel;
        [SerializeField] private TextMeshProUGUI _speakerText;
        [SerializeField] private TextMeshProUGUI _contentText;
        [Tooltip("다음 대사로 넘어갈 때 재생합니다.")]
        [SerializeField] private SoundCue _advanceSound;

        public bool IsOpen { get; private set; }

        [SerializeField] private InputAction _advanceAction;

        private Action _onAdvance;

        private void Awake()
        {
            _advanceAction.performed += _ => { if (IsOpen) _onAdvance?.Invoke(); };
        }

        public void Open(string speaker, string content, Action onAdvance)
        {
            _onAdvance = onAdvance;
            _speakerText.text = speaker;
            _contentText.text = content;
            _panel.SetActive(true);
            IsOpen = true;
            Managers.Instance.Player.Input.SetInputBlocked(true);
            Managers.Instance.Game.Pause();
            Managers.Instance.UI.InGameUI.SetHUDActive(false);
        }

        public void UpdateContent(string content)
        {
            _contentText.text = content;
            Managers.Instance.Sound.Play(_advanceSound);
        }

        public void Close()
        {
            _onAdvance = null;
            _panel.SetActive(false);
            IsOpen = false;
            Managers.Instance.Game.Resume();
            Managers.Instance.UI.InGameUI.SetHUDActive(true);
            StartCoroutine(UnblockInputNextFrame());
        }

        // 바로 풀면 대화를 닫은 Space가 같은 프레임에 점프로도 처리된다.
        private IEnumerator UnblockInputNextFrame()
        {
            yield return null;
            Managers.Instance.Player.Input.SetInputBlocked(false);
        }

        private void OnEnable() => _advanceAction.Enable();
        private void OnDisable() => _advanceAction.Disable();
    }
}
