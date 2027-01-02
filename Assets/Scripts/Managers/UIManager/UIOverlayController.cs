namespace ProjectRE
{
    using DG.Tweening;
    using UnityEngine;

    public class UIOverlayController : MonoBehaviour
    {
        [SerializeField] private CanvasGroup _screenFade;
        [SerializeField] private LoadingUI _loading;

        public LoadingUI Loading => _loading;

        public void FadeIn(float duration) => StartScreenFade(1f, duration);
        public void FadeOut(float duration) => StartScreenFade(0f, duration);
        public void ShowLoading(bool show) { if (show) _loading.Show(); else _loading.Hide(); }

        // 진행 중인 페이드를 멈추고 현재 Alpha에서 이어 간다. 시간 정지와 무관하게 진행하고, 화면이 다 보이면 입력 차단을 푼다.
        private void StartScreenFade(float targetAlpha, float duration)
        {
            _screenFade.DOKill();
            _screenFade.blocksRaycasts = true;
            _screenFade.DOFade(targetAlpha, duration).SetEase(Ease.Linear)
                .SetUpdate(true).SetLink(gameObject)
                .OnComplete(() => _screenFade.blocksRaycasts = targetAlpha > 0f);
        }
    }
}
