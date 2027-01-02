namespace ProjectRE
{
    using System;
    using DG.Tweening;
    using UnityEngine;

    /// <summary>보스 이름을 크게 띄운 뒤, 제 크기로 줄이면서 체력 바를 드러내는 등장 순서를 재생한다.</summary>
    public sealed class BossHealthBarIntro : MonoBehaviour
    {
        [SerializeField] private CanvasGroup _name;
        [SerializeField] private CanvasGroup _bar;
        [Tooltip("이름이 다 나타날 때까지의 시간(초)입니다.")]
        [SerializeField, Min(0f)] private float _nameFadeTime = 0.5f;
        [Tooltip("이름이 크게 머무는 시간(초)입니다.")]
        [SerializeField, Min(0f)] private float _nameHoldTime = 0.4f;
        [Tooltip("이름이 제 크기로 줄고 체력 바가 드러나는 시간(초)입니다.")]
        [SerializeField, Min(0f)] private float _settleTime = 0.35f;
        [Tooltip("처음 나타날 때 이름의 배율입니다.")]
        [SerializeField, Min(1f)] private float _nameStartScale = 1.75f;

        private Sequence _sequence;

        /// <summary>체력 바가 드러나기 시작할 때 onBarShown을 부른다. 체력은 이때부터 채운다.</summary>
        public void Play(Action onBarShown)
        {
            Stop();
            _name.alpha = 0f;
            _name.transform.localScale = Vector3.one * _nameStartScale;
            _bar.alpha = 0f;
            _sequence = DOTween.Sequence()
                .Append(_name.DOFade(1f, _nameFadeTime))
                .AppendInterval(_nameHoldTime)
                .AppendCallback(() => onBarShown())
                .Append(_bar.DOFade(1f, _settleTime))
                .Join(_name.transform.DOScale(1f, _settleTime).SetEase(Ease.OutCubic));
        }

        public void Stop() => _sequence?.Kill();

        private void OnDestroy() => Stop();
    }
}
