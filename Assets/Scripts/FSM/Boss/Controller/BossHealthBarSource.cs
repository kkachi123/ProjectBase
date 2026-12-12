namespace ProjectRE
{
    using System;
    using System.Collections;
    using UniRx;
    using UnityEngine;

    /// <summary>교전 시작에 보스 이름·체력을 보스 체력 바에 띄우고, 사망·비활성화 때 내린다.</summary>
    [RequireComponent(typeof(BossEngagement))]
    public sealed class BossHealthBarSource : MonoBehaviour
    {
        [SerializeField] private BossProfile _profile;
        [Tooltip("보스가 죽은 뒤 체력 바를 숨기기까지의 실제 시간(초)입니다.")]
        [SerializeField, Min(0f)] private float _hideDelayAfterDeath = 1f;

        private BossEngagement _engagement;
        private Health _health;
        private BossHealthBar _bar;
        private IDisposable _deathSubscription;
        private Coroutine _hideRoutine;

        private void Awake()
        {
            // Managers 없이 실행한 Scene(InGame 등)에는 체력 바 UI가 없다.
            if (Managers.Instance == null) return;

            _health = GetComponent<Health>();
            _engagement = GetComponent<BossEngagement>();
            _engagement.Engaged += ShowBar;
        }

        private void OnDestroy()
        {
            if (_engagement == null) return;

            _engagement.Engaged -= ShowBar;
        }

        // 리스폰·맵 이동으로 보스가 내려가면 체력 바도 바로 내린다.
        private void OnDisable() => HideBar();

        private void ShowBar()
        {
            _bar = Managers.Instance.UI.InGameUI.BossHealthBar;
            _bar.Show(_profile.DisplayName, _health);
            _deathSubscription = _health.IsDead
                .Where(isDead => isDead)
                .First()
                .Subscribe(_ => _hideRoutine = StartCoroutine(HideAfterDeath()));
        }

        private IEnumerator HideAfterDeath()
        {
            yield return new WaitForSecondsRealtime(_hideDelayAfterDeath);
            _hideRoutine = null;
            HideBar();
        }

        private void HideBar()
        {
            _deathSubscription?.Dispose();
            _deathSubscription = null;
            if (_hideRoutine != null)
            {
                StopCoroutine(_hideRoutine);
                _hideRoutine = null;
            }

            // Title로 갈 때는 Play Scene의 체력 바가 먼저 파괴될 수 있다.
            if (_bar != null) _bar.Hide();
            _bar = null;
        }
    }
}
