namespace ProjectRE
{
    using UnityEngine;

    /// <summary>보스가 처음 등장을 시작할 때 등장 효과음을 한 번 재생한다.</summary>
    [RequireComponent(typeof(BossEngagement))]
    public sealed class BossEngageSoundEmitter : MonoBehaviour
    {
        [SerializeField] private SoundCue _engage;

        private BossEngagement _engagement;

        private void Awake()
        {
            _engagement = GetComponent<BossEngagement>();
            _engagement.EntranceStarted += PlayEngage;
        }

        private void OnDestroy()
        {
            _engagement.EntranceStarted -= PlayEngage;
        }

        private void PlayEngage() => Managers.Instance.Sound.Play(_engage);
    }
}
