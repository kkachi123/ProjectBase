namespace ProjectRE
{
    using UnityEngine;

    /// <summary>Player가 밟은 바닥의 소리 세트를 찾는다.</summary>
    [RequireComponent(typeof(GroundDetector))]
    public sealed class PlayerGroundSurface : MonoBehaviour
    {
        [Tooltip("밟은 바닥보다 먼저 확인할 구역의 레이어입니다.")]
        [SerializeField] private LayerMask _zoneLayers;
        [Tooltip("구역, 바닥, 맵 어디에도 지정이 없을 때 쓰는 소리입니다.")]
        [SerializeField] private GroundSoundSet _defaultSounds;

        private GroundDetector _ground;

        private void Awake() => _ground = GetComponent<GroundDetector>();

        /// <summary>마지막으로 밟은 자리의 구역, 밟은 바닥, 맵 기본 순서로 찾는다.</summary>
        public GroundSoundSet Sounds
        {
            get
            {
                Collider2D zone = Physics2D.OverlapPoint(_ground.GroundPoint, _zoneLayers);
                Collider2D source = zone != null ? zone : _ground.GroundCollider;
                GroundSurface surface = source.GetComponentInParent<GroundSurface>();
                return surface != null ? surface.Sounds : _defaultSounds;
            }
        }
    }
}
