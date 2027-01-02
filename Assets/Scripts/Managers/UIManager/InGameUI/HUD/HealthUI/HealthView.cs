namespace ProjectRE
{
    using DG.Tweening;
    using UniRx;
    using UnityEngine;
    using UnityEngine.UI;

    /// <summary>현재 체력 비율로 막대를 채운다.</summary>
    public class HealthView : MonoBehaviour
    {
        [SerializeField] private Image hpBarImage;

        private CompositeDisposable _bindings = new();
        private Tween _currentTween;

        public void Bind(Health health)
        {
            Unbind();

            health.CurrentHealth.Subscribe(current => Fill(current / health.MaxHealth)).AddTo(_bindings);
        }

        public void Unbind()
        {
            _bindings.Dispose();
            _bindings = new CompositeDisposable();

            _currentTween?.Kill();
            _currentTween = null;
        }

        /// <summary>막대를 바로 비운다. 다음 `Bind`에서 처음부터 차오른다.</summary>
        public void Empty() => hpBarImage.fillAmount = 0f;

        private void OnDestroy()
        {
            Unbind();
        }

        private void Fill(float ratio)
        {
            _currentTween?.Kill();
            _currentTween = hpBarImage.DOFillAmount(ratio, 0.5f).SetEase(Ease.OutCubic);
        }
    }
}
