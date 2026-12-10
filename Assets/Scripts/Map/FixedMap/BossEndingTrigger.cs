namespace ProjectRE
{
    using System;
    using System.Collections;
    using UniRx;
    using UnityEngine;

    /// <summary>보스가 죽고 사망 연출이 끝나 사라지면 지연 시간 뒤 Run을 종료해 엔딩으로 넘어간다.</summary>
    public class BossEndingTrigger : MonoBehaviour
    {
        [SerializeField] private Health _bossHealth;
        [Tooltip("보스가 사라진 뒤 엔딩 메시지까지 기다리는 시간(초)입니다.")]
        [SerializeField, Min(0f)] private float _delayAfterDeath = 1f;

        private IDisposable _deathSubscription;

        private void Start()
        {
            // 맵 Scene을 Run 없이 그대로 Play하면 Managers가 없다.
            if (Managers.Instance == null) return;

            _deathSubscription = _bossHealth.IsDead.Where(isDead => isDead).First().Subscribe(_ => StartCoroutine(EndRunAfterBossRemoved()));
        }

        private IEnumerator EndRunAfterBossRemoved()
        {
            // 보스는 사망 애니메이션이 끝나면 스스로 파괴된다.
            yield return new WaitUntil(() => _bossHealth == null);
            yield return new WaitForSeconds(_delayAfterDeath);
            Managers.Instance.AdventureRun.EndRun();
        }

        private void OnDestroy() => _deathSubscription?.Dispose();
    }
}
