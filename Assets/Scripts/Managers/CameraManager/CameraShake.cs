namespace ProjectRE
{
    using UnityEngine;

    /// <summary>추적이 끝난 카메라 위치에 줄어드는 흔들림 오프셋을 더한다.</summary>
    [DefaultExecutionOrder(100)]
    public class CameraShake : MonoBehaviour
    {
        private CameraShakeSettings _current;
        private float _elapsed;

        /// <summary>남은 흔들림보다 세면 새 흔들림으로 바꾼다.</summary>
        public void Shake(CameraShakeSettings settings)
        {
            if (settings.amplitude < RemainingAmplitude) return;

            _current = settings;
            _elapsed = 0f;
        }

        private float RemainingAmplitude =>
            _elapsed >= _current.duration ? 0f : _current.amplitude * (1f - _elapsed / _current.duration);

        // CameraFollow2D가 매 프레임 추적 위치를 다시 쓰므로 오프셋이 누적되지 않는다.
        private void LateUpdate()
        {
            float amplitude = RemainingAmplitude;
            if (amplitude <= 0f) return;

            transform.position += (Vector3)(Random.insideUnitCircle * amplitude);
            _elapsed += Time.unscaledDeltaTime;
        }
    }
}
