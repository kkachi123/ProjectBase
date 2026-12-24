namespace ProjectRE
{
    using UnityEngine;

    /// <summary>벽이 맞거나 부서질 때 파편·소리·화면 흔들림을 낸다. 벽이 꺼진 뒤에도 파편이 남도록 벽의 부모에 둔다.</summary>
    public sealed class BreakableWallFeedback : MonoBehaviour
    {
        [SerializeField] private BreakableWall _wall;
        [Tooltip("파편을 뿌릴 Particle System입니다. 스스로 재생하지 않게 둡니다.")]
        [SerializeField] private ParticleSystem _debris;

        [Header("맞을 때")]
        [SerializeField] private SoundCue _crackSound;
        [SerializeField, Min(0)] private int _crackDebrisCount = 6;

        [Header("부서질 때")]
        [SerializeField] private SoundCue _breakSound;
        [SerializeField, Min(0)] private int _breakDebrisCount = 30;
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
            _debris.Emit(_breakDebrisCount);
            Managers.Instance.Sound.Play(_breakSound);
            Managers.Instance.Camera.Shake(_breakShake);
        }
    }
}
