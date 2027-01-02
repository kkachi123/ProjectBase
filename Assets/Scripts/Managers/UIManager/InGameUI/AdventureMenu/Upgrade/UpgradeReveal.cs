namespace ProjectRE
{
    using DG.Tweening;
    using UnityEngine;

    /// <summary>강화 화면의 칸 하나를 켜고 끄며, 새로 얻었으면 크게 내려앉아 번쩍이게 한다.</summary>
    public sealed class UpgradeReveal : MonoBehaviour
    {
        [SerializeField] private CanvasGroup _group;
        [Tooltip("내려앉은 순간 번쩍이는 빛입니다.")]
        [SerializeField] private CanvasGroup _flash;
        [SerializeField, Min(1f)] private float _startScale = 1.8f;
        [Tooltip("나타나 제자리에 내려앉는 시간(초)입니다.")]
        [SerializeField, Min(0f)] private float _landTime = 0.3f;
        [Tooltip("번쩍임이 사라지는 시간(초)입니다.")]
        [SerializeField, Min(0f)] private float _flashTime = 0.5f;

        private Sequence _sequence;

        public void Hide() => gameObject.SetActive(false);

        public void Show() => gameObject.SetActive(true);

        public void Reveal(float delay = 0f)
        {
            Show();
            _group.alpha = 0f;
            transform.localScale = Vector3.one * _startScale;
            _sequence = DOTween.Sequence().SetUpdate(true).SetDelay(delay)
                .Append(_group.DOFade(1f, _landTime))
                .Join(transform.DOScale(1f, _landTime).SetEase(Ease.InCubic))
                .AppendCallback(() => _flash.alpha = 1f)
                .Append(_flash.DOFade(0f, _flashTime));
        }

        // 연출 도중에 화면을 닫아도 다음에는 채워진 모습으로 보이게 끝낸다.
        private void OnDisable() => _sequence?.Kill(true);
    }
}
