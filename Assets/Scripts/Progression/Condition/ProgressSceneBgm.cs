namespace ProjectRE
{
    using UniRx;
    using UnityEngine;

    /// <summary>진행 조건에 따라 맵 배경음을 고른다. 맵에 있는 동안 조건을 만족하면 바로 바꾼다.</summary>
    public sealed class ProgressSceneBgm : ProgressReaction
    {
        [SerializeField] private SoundCue _beforeMet;
        [SerializeField] private SoundCue _afterMet;
        [SerializeField] private BossEngagement _engagement;
        [SerializeField] private SoundCue _battle;
        private bool _isMet;

        /// <summary>보스방은 교전이 시작되거나 끝날 때도 배경음을 갱신한다. 맵이 내려가며 끝난 교전은 제외한다.</summary>
        private void OnEnable()
        {
            if (_engagement != null)
                _engagement.IsEngaged.SkipLatestValueOnSubscribe().TakeUntilDisable(this)
                    .Where(_ => gameObject.scene.isLoaded)
                    .Subscribe(_ => Apply(_isMet));
        }

        /// <summary>처치 후 음악을 우선하고 교전 중에는 전투 음악을 유지한다.</summary>
        protected override void Apply(bool isMet)
        {
            _isMet = isMet;
            bool fighting = _engagement != null && _engagement.IsEngaged.Value;
            Managers.Instance.Sound.PlayBgm(isMet ? _afterMet : fighting ? _battle : _beforeMet);
        }
    }
}
