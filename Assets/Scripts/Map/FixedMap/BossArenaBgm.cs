namespace ProjectRE
{
    using UniRx;
    using UnityEngine;

    /// <summary>전투 구역이 잠기면 배경음을 전투 곡으로 바꾼다.</summary>
    public sealed class BossArenaBgm : MonoBehaviour
    {
        [SerializeField] private BossArenaLock _lock;
        [SerializeField, Tooltip("전투가 시작될 때 재생합니다. 맵에 들어올 때의 곡은 SceneBgm에서 정합니다.")]
        private SoundCue _battle;

        private void OnEnable() =>
            _lock.IsLocked.Where(locked => locked).TakeUntilDisable(this)
                .Subscribe(_ => Managers.Instance.Sound.PlayBgm(_battle));
    }
}
