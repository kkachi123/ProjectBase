namespace ProjectRE
{
    using System;
    using System.Collections;
    using UnityEngine;
    using UnityEngine.InputSystem;
    using DG.Tweening;
    using TMPro;

    /// <summary>대화창을 여닫고 문장을 한 글자씩 보여준다. 입력은 문장 완성과 다음 대사로 나눈다.</summary>
    public class UIDialogueController : MonoBehaviour
    {
        [SerializeField] private GameObject _panel;
        [SerializeField] private TextMeshProUGUI _speakerText;
        [SerializeField] private TextMeshProUGUI _contentText;
        [Tooltip("1초에 보여 줄 글자 수입니다.")]
        [SerializeField, Min(1f)] private float _charactersPerSecond = 30f;
        [Tooltip("문장이 다 나오면 나타나는 화살표입니다.")]
        [SerializeField] private RectTransform _advanceArrow;
        [Tooltip("다음 대사로 넘어갈 때 재생합니다.")]
        [SerializeField] private SoundCue _advanceSound;

        public bool IsOpen { get; private set; }

        [SerializeField] private InputAction _advanceAction;

        private Action _onAdvance;
        private Tween _typing;

        private void Awake()
        {
            _advanceAction.performed += _ => { if (IsOpen) Advance(); };

            // 화살표가 아래로 까딱이는 움직임을 계속 반복한다.
            _advanceArrow.DOAnchorPosY(-9f, 0.35f).SetRelative()
                .SetEase(Ease.InOutSine).SetLoops(-1, LoopType.Yoyo)
                .SetUpdate(true).SetLink(gameObject);
        }

        public void Open(string speaker, string content, Action onAdvance)
        {
            _onAdvance = onAdvance;
            _speakerText.text = speaker;
            _panel.SetActive(true);
            ShowContent(content);
            IsOpen = true;
            Managers.Instance.Player.Input.SetInputBlocked(true);
            Managers.Instance.Game.Pause();
            Managers.Instance.UI.InGameUI.SetHUDActive(false);
        }

        public void UpdateContent(string content)
        {
            ShowContent(content);
            Managers.Instance.Sound.Play(_advanceSound);
        }

        // 문장을 한 글자씩 보여주고, 다 나오면 화살표를 켠다. 줄바꿈이 흔들리지 않도록 문장은 먼저 다 넣는다.
        private void ShowContent(string content)
        {
            _contentText.text = content;
            _contentText.maxVisibleCharacters = 0;
            _advanceArrow.gameObject.SetActive(false);

            // 대화 중에는 게임 시간이 멈추므로 실제 시간으로 재생한다.
            _typing = _contentText.DOMaxVisibleCharacters(content.Length, _charactersPerSecond)
                .SetSpeedBased().SetEase(Ease.Linear)
                .SetUpdate(true).SetLink(gameObject)
                .OnComplete(() => _advanceArrow.gameObject.SetActive(true));
        }

        // 글자가 나오는 중이면 먼저 문장을 다 보여주고, 다 나왔으면 다음으로 넘긴다.
        private void Advance()
        {
            if (_typing.IsActive()) _typing.Complete();
            else _onAdvance?.Invoke();
        }

        public void Close()
        {
            _onAdvance = null;
            _typing.Kill();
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
