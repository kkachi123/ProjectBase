namespace ProjectRE
{
    using UnityEngine;

    /// <summary>클립 Animation Event에 지정한 효과음을 그 프레임에 재생한다. Animator가 있는 오브젝트에 붙인다.</summary>
    public class AnimationSoundRelay : MonoBehaviour
    {
        private SoundManager _sound;

        private void Start() => _sound = Managers.Instance.Sound;

        /// <summary>클립 Animation Event가 호출한다.</summary>
        public void PlaySound(SoundCue cue) => _sound.Play(cue);
    }
}
