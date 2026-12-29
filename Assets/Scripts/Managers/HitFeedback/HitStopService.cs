namespace ProjectRE
{
    using System.Collections;
    using UnityEngine;

    /// <summary>정해진 실제 시간 동안 시간 배속을 낮췄다가 되돌린다.</summary>
    public class HitStopService : MonoBehaviour
    {
        private Coroutine _hitStop;
        private float _endsAt;

        /// <summary>같은 배속의 요청이 겹치면 실제 시간이 더 늦게 끝나는 쪽을 유지한다.</summary>
        public void Stop(float duration, float timeScale)
        {
            float endsAt = Time.unscaledTime + duration;
            if (_hitStop != null && Mathf.Approximately(Time.timeScale, timeScale) && endsAt <= _endsAt)
                return;

            if (_hitStop != null) StopCoroutine(_hitStop);
            _endsAt = endsAt;
            _hitStop = StartCoroutine(RunHitStop(duration, timeScale));
        }

        /// <summary>일시정지나 Scene 전환이 배속을 바꿨으면 해당 값을 유지한다.</summary>
        private IEnumerator RunHitStop(float duration, float timeScale)
        {
            Time.timeScale = timeScale;
            yield return new WaitForSecondsRealtime(duration);

            // 그사이 일시정지나 Scene 전환이 배속을 바꿨으면 그 값을 유지한다.
            if (Mathf.Approximately(Time.timeScale, timeScale))
                Time.timeScale = 1f;
            _hitStop = null;
        }
    }
}
