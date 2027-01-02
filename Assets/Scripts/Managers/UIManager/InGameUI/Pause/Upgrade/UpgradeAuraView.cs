namespace ProjectRE
{
    using DG.Tweening;
    using UnityEngine;

    /// <summary>모은 비율만큼 기사 뒤의 빛을 키운다.</summary>
    public sealed class UpgradeAuraView : MonoBehaviour
    {
        [Tooltip("첫 조각을 얻기 직전의 크기입니다. 모두 모으면 1이 됩니다.")]
        [SerializeField, Range(0f, 1f)] private float _minScale = 0.45f;
        [SerializeField, Min(0f)] private float _growTime = 0.8f;

        private Tween _tween;

        public void Show(float ratio, bool isAnimated)
        {
            float scale = ratio > 0f ? Mathf.Lerp(_minScale, 1f, ratio) : 0f;
            _tween?.Kill();
            if (isAnimated) _tween = transform.DOScale(scale, _growTime).SetEase(Ease.OutCubic).SetUpdate(true);
            else transform.localScale = Vector3.one * scale;
        }

        private void OnDestroy() => _tween?.Kill();
    }
}
