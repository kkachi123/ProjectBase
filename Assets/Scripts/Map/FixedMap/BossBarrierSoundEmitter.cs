namespace ProjectRE
{
    using UniRx;
    using UnityEngine;

    /// <summary>교전이 시작되어 장벽이 닫힐 때마다 닫히는 소리를 한 번 재생한다.</summary>
    public sealed class BossBarrierSoundEmitter : MonoBehaviour
    {
        [SerializeField] private BossEngagement _engagement;
        [SerializeField] private SoundCue _close;

        private void OnEnable() =>
            _engagement.IsEngaged.Where(engaged => engaged).TakeUntilDisable(this)
                .Subscribe(_ => Managers.Instance.Sound.Play(_close));
    }
}
