namespace ProjectRE
{
    using TMPro;
    using UnityEngine;

    /// <summary>보스 이름과 체력 바를 등장 연출과 함께 띄우고 내린다.</summary>
    public sealed class BossHealthBar : MonoBehaviour
    {
        [SerializeField] private TextMeshProUGUI _nameText;
        [SerializeField] private HealthView _healthView;
        [SerializeField] private BossHealthBarIntro _intro;

        public void Show(string displayName, Health health)
        {
            _nameText.text = displayName;
            _healthView.Empty();
            gameObject.SetActive(true);
            _intro.Play(() => _healthView.Bind(health));
        }

        public void Hide()
        {
            _intro.Stop();
            _healthView.Unbind();
            gameObject.SetActive(false);
        }
    }
}
