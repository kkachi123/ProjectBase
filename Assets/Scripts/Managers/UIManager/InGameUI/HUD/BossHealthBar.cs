namespace ProjectRE
{
    using TMPro;
    using UnityEngine;

    /// <summary>보스 이름과 체력 바를 표시한다.</summary>
    public sealed class BossHealthBar : MonoBehaviour
    {
        [SerializeField] private TextMeshProUGUI _nameText;
        [SerializeField] private HealthView _healthView;
        [field: SerializeField] public BossIntroCaption IntroCaption { get; private set; }

        public void Show(string displayName, Health health)
        {
            _nameText.text = displayName;
            _healthView.Bind(new HealthViewModel(health));
            gameObject.SetActive(true);
        }

        public void Hide()
        {
            _healthView.Unbind();
            gameObject.SetActive(false);
        }
    }
}
