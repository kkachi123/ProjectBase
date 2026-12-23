namespace ProjectRE
{
    using UnityEngine;

    /// <summary>진행 조건에 따라 맵 배경음을 고른다. 맵에 있는 동안 조건을 만족하면 바로 바꾼다.</summary>
    public sealed class ProgressSceneBgm : ProgressReaction
    {
        [SerializeField] private SoundCue _beforeMet;
        [SerializeField] private SoundCue _afterMet;

        protected override void Apply(bool isMet) =>
            Managers.Instance.Sound.PlayBgm(isMet ? _afterMet : _beforeMet);
    }
}
