namespace ProjectRE
{
    using System.Collections;
    using UnityEngine;

    /// <summary>정해진 실제 시간 동안 시간 배속을 낮췄다가 되돌린다.</summary>
    public class HitStopService : MonoBehaviour
    {
        private Coroutine _hitStop;

        /// <summary>진행 중인 히트 스톱이 있으면 새 시간으로 다시 시작한다.</summary>
        public void Stop(float duration, float timeScale)
        {
            if (_hitStop != null) StopCoroutine(_hitStop);
            _hitStop = StartCoroutine(RunHitStop(duration, timeScale));
        }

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
