namespace ProjectRE
{
    using UnityEngine;

    /// <summary>보스가 처음 전투를 시작할 때 등장 효과음을 한 번 재생한다.</summary>
    [RequireComponent(typeof(BossEngagement))]
    public sealed class BossEngageSoundEmitter : MonoBehaviour
    {
        [SerializeField] private SoundCue _engage;

        private BossEngagement _engagement;

        private void Awake()
        {
            // Managers 없이 실행한 Scene(InGame 등)에는 SoundManager가 없다.
            if (Managers.Instance == null) return;

            _engagement = GetComponent<BossEngagement>();
            _engagement.Engaged += PlayEngage;
        }

        private void OnDestroy()
        {
            if (_engagement == null) return;

            _engagement.Engaged -= PlayEngage;
        }

        private void PlayEngage() => Managers.Instance.Sound.Play(_engage);
    }
}
