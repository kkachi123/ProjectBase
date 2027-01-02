namespace ProjectRE
{
    using UnityEngine;

    /// <summary>바닥 한 종류의 발걸음과 착지음.</summary>
    [CreateAssetMenu(menuName = "ProjectRE/Sound/Ground Sound Set")]
    public class GroundSoundSet : ScriptableObject
    {
        [Tooltip("발 번호(이동 클립 Event의 정수 인자) 순서의 발걸음 Cue입니다.")]
        [SerializeField] private SoundCue[] _footsteps;
        [SerializeField] private SoundCue _land;

        public SoundCue[] Footsteps => _footsteps;
        public SoundCue Land => _land;
    }
}
