namespace ProjectRE
{
    using UnityEngine;

    /// <summary>켜져 있는 동안 소리 하나를 이어서 낸다. 음량 설정과 거리를 계속 따르고 일시정지 중에는 멈춘다.</summary>
    [RequireComponent(typeof(AudioSource))]
    public sealed class SustainedSoundEmitter : MonoBehaviour
    {
        [SerializeField] private SoundCue _cue;
        [Tooltip("끄면 한 번만 재생하고, 도중에 이 컴포넌트가 꺼지면 바로 멈춥니다.")]
        [SerializeField] private bool _loop = true;
        [Tooltip("끄면 거리와 상관없이 같은 크기로 들립니다.")]
        [SerializeField] private bool _usesDistance = true;

        private AudioSource _source;

        private void Awake()
        {
            _source = GetComponent<AudioSource>();
            _source.clip = _cue.Clips[0];
            _source.loop = _loop;
        }

        private void OnEnable()
        {
            ApplyOutput();
            _source.Play();
        }

        private void OnDisable() => _source.Stop();

        private void LateUpdate()
        {
            ApplyOutput();
            if (Managers.Instance.Game.State == GameManager.GameState.Paused) _source.Pause();
            else _source.UnPause();
        }

        private void ApplyOutput()
        {
            SoundManager sound = Managers.Instance.Sound;
            if (_usesDistance) sound.ApplyOutputAt(_source, _cue, transform.position);
            else sound.ApplyOutput(_source, _cue);
        }
    }
}
