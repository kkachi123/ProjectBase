namespace ProjectRE
{
    using System.Collections;
    using UnityEngine;

    /// <summary>보스가 모습을 드러낼 때 이름·체력을 보스 체력 바에 띄우고, 사망·비활성화 때 내린다.</summary>
    [RequireComponent(typeof(BossEngagement))]
    public sealed class BossHealthBarSource : MonoBehaviour
    {
        [SerializeField] private BossProfile _profile;
        [SerializeField] private bool _showIntroCaption;
        [Tooltip("등장 자막이 떠 있는 시간(초)입니다.")]
        [SerializeField, Min(0f)] private float _introCaptionTime = 1f;
        [Tooltip("보스가 죽은 뒤 체력 바를 숨기기까지의 실제 시간(초)입니다.")]
        [SerializeField, Min(0f)] private float _hideDelayAfterDeath = 1f;

        private BossEngagement _engagement;
        private Health _health;
        private BossHealthBar _bar;
        private Coroutine _hideRoutine;

        private void Awake()
        {
            _health = GetComponent<Health>();
            _engagement = GetComponent<BossEngagement>();
            _engagement.Revealed += ShowBar;
            _health.Died += OnDied;
        }

        private void OnDestroy()
        {
            _engagement.Revealed -= ShowBar;
            _health.Died -= OnDied;
        }

        // 리스폰·맵 이동으로 보스가 내려가면 체력 바도 바로 내린다.
        private void OnDisable() => HideBar();

        /// <summary>체력 바와 해당 맵에서 사용할 등장 자막을 표시한다.</summary>
        private void ShowBar()
        {
            _bar = Managers.Instance.UI.InGameUI.BossHealthBar;
            _bar.Show(_profile.DisplayName, _health);
            if (_showIntroCaption)
                _bar.IntroCaption.Show(_profile.DisplayName, _engagement, _introCaptionTime);
        }

        private void OnDied() => _hideRoutine = StartCoroutine(HideAfterDeath());

        private IEnumerator HideAfterDeath()
        {
            yield return new WaitForSecondsRealtime(_hideDelayAfterDeath);
            _hideRoutine = null;
            HideBar();
        }

        private void HideBar()
        {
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
