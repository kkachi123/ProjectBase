namespace ProjectRE
{
    using System.Collections;
    using UnityEngine;

    // 맵 교체 전후의 화면 가림(페이드·일시정지)과 해제를 공용으로 처리한다.
    public class ScreenTransition
    {
        private readonly GameManager _game;
        private readonly UIOverlayController _overlay;
        private readonly float _fadeTime;

        public ScreenTransition(GameManager game, UIOverlayController overlay, float fadeTime)
        {
            _game = game;
            _overlay = overlay;
            _fadeTime = fadeTime;
        }

        // 화면을 가린다. pauseFirst면 페이드 전에 정지해 가리는 동안 Player가 움직이지 않는다.
        public IEnumerator Cover(bool pauseFirst)
        {
            if (pauseFirst) _game.Pause();
            _overlay.FadeIn(_fadeTime);
            yield return new WaitForSecondsRealtime(_fadeTime);
            if (!pauseFirst) _game.Pause();
        }

        // 게임을 재개하고 화면 가림을 해제한다.
        public void Reveal()
        {
            _game.Resume();
            _overlay.FadeOut(_fadeTime);
        }

        // 게임을 재개하고 화면이 완전히 보일 때까지 기다린다.
        public IEnumerator RevealAndWait()
        {
            Reveal();
            yield return new WaitForSecondsRealtime(_fadeTime);
        }
    }
}
