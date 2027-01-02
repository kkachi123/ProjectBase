namespace ProjectRE
{
    using DG.Tweening;
    using UnityEngine;

    /// <summary>받은 조작 안내를 잠깐 보여주고 지운다. 보여주는 중에 새로 받으면 바꿔 보여준다.</summary>
    public sealed class ControlHintView : MonoBehaviour
    {
        [SerializeField] private CanvasGroup _group;
        [SerializeField] private ControlHintRow _row;
        [SerializeField, Min(0f)] private float _fadeTime = 0.3f;
        [Tooltip("다 나타난 뒤 머무는 시간(초)입니다. 대화나 메뉴로 게임이 멈춘 동안은 세지 않습니다.")]
        [SerializeField, Min(0f)] private float _holdTime = 4.5f;

        private Sequence _sequence;

        public void Show(ControlHint hint)
        {
            _sequence?.Kill();
            _row.Show(hint);
            _sequence = DOTween.Sequence()
                .Append(_group.DOFade(1f, _fadeTime))
                .AppendInterval(_holdTime)
                .Append(_group.DOFade(0f, _fadeTime));
        }

        private void OnDestroy() => _sequence?.Kill();
    }
}
