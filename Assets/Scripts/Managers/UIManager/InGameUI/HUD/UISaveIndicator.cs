namespace ProjectRE
{
    using DG.Tweening;
    using UnityEngine;

    /// <summary>저장이 끝나면 저장 표시를 잠깐 보여준다. 연속 저장은 표시 시간을 처음부터 다시 센다.</summary>
    public class UISaveIndicator : MonoBehaviour
    {
        [SerializeField] private GameObject _label;
        [Tooltip("저장 표시를 보여주는 실제 시간(초)입니다.")]
        [SerializeField, Min(0f)] private float _displayDuration = 1.5f;

        private Tween _hide;

        private void OnEnable()
        {
            _label.SetActive(false);
            Managers.Instance.Save.Saved += Show;
        }

        private void OnDisable() => Managers.Instance.Save.Saved -= Show;

        private void Show()
        {
            _label.SetActive(true);
            _hide.Kill();
            _hide = DOVirtual.DelayedCall(_displayDuration, () => _label.SetActive(false)).SetLink(gameObject);
        }
    }
}
