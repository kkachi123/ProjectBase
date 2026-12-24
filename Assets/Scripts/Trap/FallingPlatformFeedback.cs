namespace ProjectRE
{
    using System.Collections;
    using DG.Tweening;
    using UnityEngine;

    /// <summary>떨어지는 발판의 떨림·부스러기·소리와, 사라지고 다시 나타나는 모습을 낸다.</summary>
    public sealed class FallingPlatformFeedback : MonoBehaviour
    {
        [SerializeField] private FallingPlatform _platform;
        [Tooltip("떨리는 그림입니다. 밟는 면이 함께 움직이지 않도록 발판의 자식에 둡니다.")]
        [SerializeField] private SpriteRenderer _visual;
        [Tooltip("예고하는 동안 떨어지는 부스러기입니다. 스스로 재생하지 않게 둡니다.")]
        [SerializeField] private ParticleSystem _debris;

        [Header("예고")]
        [SerializeField] private SoundCue _crumbleSound;
        [Tooltip("좌우로 한 번 움직이는 간격(초)입니다.")]
        [SerializeField, Min(0.01f)] private float _shakeInterval = 0.085f;
        [Tooltip("좌우로 움직이는 거리입니다. 1픽셀은 0.03125입니다.")]
        [SerializeField, Min(0f)] private float _shakeDistance = 0.03125f;
        [Tooltip("떨어지기 직전에 더 크게 떠는 시간(초)입니다.")]
        [SerializeField, Min(0f)] private float _strongShakeDuration = 0.17f;
        [SerializeField, Min(0f)] private float _strongShakeDistance = 0.0625f;

        [Header("낙하와 복구")]
        [Tooltip("떨어지기 시작할 때와 사라질 때 한꺼번에 나오는 부스러기 수입니다.")]
        [SerializeField, Min(0)] private int _burstCount = 8;
        [SerializeField, Min(0f)] private float _fadeInDuration = 0.4f;

        private Coroutine _shake;

        private void OnEnable()
        {
            _platform.WarningStarted += OnWarningStarted;
            _platform.FallStarted += OnFallStarted;
            _platform.Vanished += OnVanished;
            _platform.Restored += OnRestored;
        }

        private void OnDisable()
        {
            _platform.WarningStarted -= OnWarningStarted;
            _platform.FallStarted -= OnFallStarted;
            _platform.Vanished -= OnVanished;
            _platform.Restored -= OnRestored;
        }

        private void OnWarningStarted()
        {
            Managers.Instance.Sound.Play(_crumbleSound);
            _debris.Play();
            _shake = StartCoroutine(Shake());
        }

        private void OnFallStarted()
        {
            StopCoroutine(_shake);
            _visual.transform.localPosition = Vector3.zero;
            _debris.Stop();
            _debris.Emit(_burstCount);
        }

        private void OnVanished()
        {
            _visual.enabled = false;
            _debris.Emit(_burstCount);
        }

        private void OnRestored()
        {
            Color color = _visual.color;
            _visual.color = new Color(color.r, color.g, color.b, 0f);
            _visual.enabled = true;
            _visual.DOFade(1f, _fadeInDuration).SetLink(gameObject);
        }

        private IEnumerator Shake()
        {
            var wait = new WaitForSeconds(_shakeInterval);
            float strongShakeTime = Time.time + _platform.WarningDuration - _strongShakeDuration;
            for (int side = 1; ; side = -side)
            {
                float distance = Time.time < strongShakeTime ? _shakeDistance : _strongShakeDistance;
                _visual.transform.localPosition = Vector3.right * (side * distance);
                yield return wait;
            }
        }
    }
}
