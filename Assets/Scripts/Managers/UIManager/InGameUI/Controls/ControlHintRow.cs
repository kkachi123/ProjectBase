namespace ProjectRE
{
    using System.Collections.Generic;
    using TMPro;
    using UnityEngine;
    using UnityEngine.UI;

    /// <summary>조작 안내 한 줄을 지금 입력 방식의 키 모양과 문구로 그린다.</summary>
    public sealed class ControlHintRow : MonoBehaviour
    {
        [SerializeField] private ControlDisplay _display;
        [SerializeField] private ControlHint _hint;
        [Tooltip("키가 들어갈 자리입니다. 조작에 필요한 수만큼 앞에서부터 켭니다.")]
        [SerializeField] private Image[] _keys;
        [Tooltip("키 자리와 같은 순서로 넣습니다.")]
        [SerializeField] private TextMeshProUGUI[] _keyLabels;
        [SerializeField] private TextMeshProUGUI _text;

        private void OnEnable()
        {
            _display.Changed += Refresh;
            Refresh();
        }

        private void OnDisable() => _display.Changed -= Refresh;

        public void Show(ControlHint hint)
        {
            _hint = hint;
            Refresh();
        }

        private void Refresh()
        {
            IReadOnlyList<string> labels = _display.Current.GetLabels(_hint.Action);
            for (int i = 0; i < _keys.Length; i++)
            {
                bool isUsed = i < labels.Count;
                _keys[i].gameObject.SetActive(isUsed);
                if (!isUsed) continue;

                _keys[i].sprite = _display.Current.KeySprite;
                _keyLabels[i].text = labels[i];
            }

            _text.text = _hint.Text;
        }
    }
}
