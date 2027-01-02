namespace ProjectRE
{
    using DG.Tweening;
    using UniRx;
    using UnityEngine;

    /// <summary>최대 체력이 늘면 막대를 오른쪽으로 늘린다.</summary>
    public sealed class HealthBarLength : MonoBehaviour
    {
        private const float StretchTime = 0.5f;

        [SerializeField] private RectTransform _bar;
        [Tooltip("최대 체력 1에 해당하는 막대 길이입니다. Canvas 기준 픽셀입니다.")]
        [SerializeField, Min(1f)] private float _widthPerHealth = 36f;

        private CompositeDisposable _bindings = new();

        public void Bind(Health health)
        {
            Unbind();
            // 최대 체력이 늘 때는 현재 체력도 함께 늘어 이 알림으로 알 수 있다.
            health.CurrentHealth.Subscribe(_ => Stretch(health.MaxHealth)).AddTo(_bindings);
        }

        public void Unbind()
        {
            _bindings.Dispose();
            _bindings = new CompositeDisposable();
        }

        private void OnDestroy()
        {
            Unbind();
            _bar.DOKill();
        }

        // 리스폰 직후에는 조각 보너스가 아직 붙지 않아 최대 체력이 잠깐 작다. 조각은 잃지 않으므로 줄이지 않는다.
        private void Stretch(float maxHealth)
        {
            float width = maxHealth * _widthPerHealth;
            if (width <= _bar.sizeDelta.x) return;

            _bar.DOKill();
            _bar.DOSizeDelta(new Vector2(width, _bar.sizeDelta.y), StretchTime).SetEase(Ease.OutCubic);
        }
    }
}
