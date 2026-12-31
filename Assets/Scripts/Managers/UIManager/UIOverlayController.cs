namespace ProjectRE
{
    using System.Collections;
    using UnityEngine;

    public class UIOverlayController : MonoBehaviour
    {
        [SerializeField] private CanvasGroup _screenFade;
        [SerializeField] private LoadingUI _loading;
        private Coroutine _screenFadeRoutine;

        public LoadingUI Loading => _loading;

        public void FadeIn(float duration) => StartScreenFade(1f, duration);
        public void FadeOut(float duration) => StartScreenFade(0f, duration);
        public void ShowLoading(bool show) { if (show) _loading.Show(); else _loading.Hide(); }

        // 기존 화면 페이드만 중단하고 현재 Alpha에서 전환.
        private void StartScreenFade(float targetAlpha, float duration)
        {
            if (_screenFadeRoutine != null)
                StopCoroutine(_screenFadeRoutine);
            _screenFade.blocksRaycasts = true;
            _screenFadeRoutine = StartCoroutine(ScreenFadeRoutine(targetAlpha, duration));
        }

        // 시간 정지와 무관한 화면 전환·완료 후 입력 차단 해제.
        private IEnumerator ScreenFadeRoutine(float targetAlpha, float duration)
        {
            float from = _screenFade.alpha;
            float elapsed = 0f;
            while (elapsed < duration)
            {
                elapsed += Time.unscaledDeltaTime;
                _screenFade.alpha = Mathf.Lerp(from, targetAlpha, elapsed / duration);
                yield return null;
            }
            _screenFade.alpha = targetAlpha;
            _screenFade.blocksRaycasts = targetAlpha > 0f;
            _screenFadeRoutine = null;
        }
    }
}
