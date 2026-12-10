namespace ProjectRE
{
    using UnityEngine;

    /// <summary>재생 지점 하나의 클립 목록과 음량. 클립을 바꿔 끼우면 소리가 교체된다.</summary>
    [CreateAssetMenu(menuName = "ProjectRE/Sound/Sound Cue")]
    public class SoundCue : ScriptableObject
    {
        [Tooltip("재생할 클립입니다. 여러 개면 재생할 때마다 하나를 고릅니다.")]
        [SerializeField] private AudioClip[] _clips;
        [SerializeField, Range(0f, 1f)] private float _volume = 1f;

        public AudioClip[] Clips => _clips;
        public float Volume => _volume;
    }
}
