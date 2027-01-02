namespace ProjectRE
{
    using UnityEngine;

    /// <summary>벽이 맞거나 부서질 때 파편·부서지는 그림·소리·화면 흔들림을 낸다. 벽이 꺼진 뒤에도 파편이 남도록 벽의 부모에 둔다.</summary>
    public sealed class BreakableWallFeedback : MonoBehaviour
    {
        [SerializeField] private BreakableWall _wall;

        [Header("맞을 때")]
        [Tooltip("작은 파편을 뿌릴 Particle System입니다. 스스로 재생하지 않게 둡니다. 그림은 벽마다 Material로 바꿉니다.")]
        [SerializeField] private ParticleSystem _debris;
        [SerializeField] private SoundCue _crackSound;
        [SerializeField, Min(0)] private int _crackDebrisCount = 6;

        [Header("부서질 때")]
        [Tooltip("벽이 무너지는 그림입니다. 벽마다 다르며, 재생이 끝나면 스스로 제거되어야 합니다.")]
        [SerializeField] private ParticleSystem _breakEffect;
        [Tooltip("벽 바닥의 가운데입니다. 무너지는 그림을 이 자리에 맞춥니다.")]
        [SerializeField] private Transform _floor;
        [SerializeField] private SoundCue _breakSound;
        [SerializeField] private CameraShakeSettings _breakShake = new() { amplitude = 0.15f, duration = 0.25f };

        private void OnEnable()
        {
            _wall.Cracked += OnCracked;
            _wall.Broken += OnBroken;
        }

        private void OnDisable()
        {
            _wall.Cracked -= OnCracked;
            _wall.Broken -= OnBroken;
        }

        private void OnCracked()
        {
            _debris.Emit(_crackDebrisCount);
            Managers.Instance.Sound.Play(_crackSound);
        }

        private void OnBroken()
        {
            Instantiate(_breakEffect, _floor.position, Quaternion.identity, transform.parent);
            Managers.Instance.Sound.Play(_breakSound);
            Managers.Instance.Camera.Shake(_breakShake);
        }
    }
}
