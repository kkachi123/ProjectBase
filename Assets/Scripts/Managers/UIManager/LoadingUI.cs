namespace ProjectRE
{
    using TMPro;
    using UnityEngine;
    using UnityEngine.UI;

    public class LoadingUI : MonoBehaviour
    {
        [SerializeField] private Slider _progressBar;
        [SerializeField] private TextMeshProUGUI _progressText;

        public void Show()
        {
            gameObject.SetActive(true);
            SetProgress(0f);
        }

        public void Hide() => gameObject.SetActive(false);

        public void SetProgress(float value)
        {
            value = Mathf.Clamp01(value);
            _progressBar.value = value;
            _progressText.text = $"{Mathf.RoundToInt(value * 100)}%";
        }
    }
}
