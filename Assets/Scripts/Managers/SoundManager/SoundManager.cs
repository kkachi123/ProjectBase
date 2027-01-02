namespace ProjectRE
{
    using System.Collections;
    using UnityEngine;

    /// <summary>효과음·배경음 재생과 채널별 음량 적용. 배경음은 두 AudioSource로 교차 전환한다.</summary>
    public class SoundManager : MonoBehaviour
    {
        [Tooltip("동시에 겹쳐 재생할 수 있는 효과음 수입니다.")]
        [SerializeField, Min(1)] private int _sfxSourceCount = 8;
        [Tooltip("배경음 교차 전환 시간(초, 실제 시간)입니다.")]
        [SerializeField, Min(0f)] private float _bgmFadeDuration = 1f;

        [Header("거리에 따른 소리")]
        [SerializeField] private SoundFalloff _falloff;

        private AudioSource[] _sfxSources;
        private readonly AudioSource[] _bgmSources = new AudioSource[2];
        // 효과음 AudioSource별 마지막 재생 시작 시각(실제 시간).
        private float[] _sfxStartTimes;
        private int _activeBgmIndex;
        private SoundCue _currentBgm;
        private Coroutine _bgmFade;

        private float _masterVolume = 1f;
        private float _bgmVolume = 1f;
        private float _sfxVolume = 1f;

        private float BgmTargetVolume => _currentBgm.Volume * _bgmVolume * _masterVolume;

        private void Awake()
        {
            _sfxSources = new AudioSource[_sfxSourceCount];
            _sfxStartTimes = new float[_sfxSourceCount];
            for (int i = 0; i < _sfxSources.Length; i++)
                _sfxSources[i] = CreateSource(loop: false);

            for (int i = 0; i < _bgmSources.Length; i++)
                _bgmSources[i] = CreateSource(loop: true);
        }

        /// <summary>효과음을 재생한다.</summary>
        public void Play(SoundCue cue)
        {
            AudioSource source = TakeSfxSource();
            ApplyOutput(source, cue);
            source.clip = PickClip(cue);
            source.Play();
        }

        /// <summary>효과음을 위치에서 나는 것처럼 재생한다. 크기와 좌우 비율은 재생을 시작할 때 정한다.</summary>
        public void PlayAt(SoundCue cue, Vector2 position)
        {
            // 들리지 않을 소리가 재생 중인 다른 소리를 끊지 않게 한다.
            if (_falloff.GetVolume(GetOffsetFromView(position)) <= 0f) return;

            AudioSource source = TakeSfxSource();
            ApplyOutputAt(source, cue, position);
            source.clip = PickClip(cue);
            source.Play();
        }

        /// <summary>효과음의 현재 음량을 적용한다.</summary>
        public void ApplyOutput(AudioSource source, SoundCue cue)
        {
            source.volume = cue.Volume * _sfxVolume * _masterVolume;
            source.panStereo = 0f;
        }

        /// <summary>효과음의 현재 음량에 위치에 따른 크기와 좌우 비율을 더해 적용한다.</summary>
        public void ApplyOutputAt(AudioSource source, SoundCue cue, Vector2 position)
        {
            Vector2 offset = GetOffsetFromView(position);
            source.volume = cue.Volume * _sfxVolume * _masterVolume * _falloff.GetVolume(offset);
            source.panStereo = _falloff.GetPan(offset);
        }

        /// <summary>배경음을 교차 전환한다. 이미 재생 중인 곡이면 그대로 둔다.</summary>
        public void PlayBgm(SoundCue cue)
        {
            if (cue == _currentBgm) return;

            _currentBgm = cue;
            if (_bgmFade != null) StopCoroutine(_bgmFade);
            _bgmFade = StartCoroutine(CrossFadeBgm(cue));
        }

        public float GetVolume(SoundChannel channel) => channel switch
        {
            SoundChannel.Master => _masterVolume,
            SoundChannel.Bgm => _bgmVolume,
            _ => _sfxVolume,
        };

        /// <summary>채널 음량(0~1)을 바꾼다. 재생 중인 배경음에는 바로, 효과음에는 다음 재생부터 적용된다.</summary>
        public void SetVolume(SoundChannel channel, float volume)
        {
            volume = Mathf.Clamp01(volume);
            switch (channel)
            {
                case SoundChannel.Master: _masterVolume = volume; break;
                case SoundChannel.Bgm: _bgmVolume = volume; break;
                case SoundChannel.Sfx: _sfxVolume = volume; break;
            }

            if (_bgmFade == null && _currentBgm != null)
                _bgmSources[_activeBgmIndex].volume = BgmTargetVolume;
        }

        // 일시정지(timeScale 0) 중에도 진행되도록 실제 시간으로 전환한다.
        private IEnumerator CrossFadeBgm(SoundCue cue)
        {
            AudioSource from = _bgmSources[_activeBgmIndex];
            _activeBgmIndex = 1 - _activeBgmIndex;
            AudioSource to = _bgmSources[_activeBgmIndex];

            to.clip = PickClip(cue);
            to.volume = 0f;
            to.Play();

            float fromStartVolume = from.volume;
            for (float elapsed = 0f; elapsed < _bgmFadeDuration; elapsed += Time.unscaledDeltaTime)
            {
                float progress = elapsed / _bgmFadeDuration;
                to.volume = BgmTargetVolume * progress;
                from.volume = fromStartVolume * (1f - progress);
                yield return null;
            }

            from.Stop();
            to.volume = BgmTargetVolume;
            _bgmFade = null;
        }

        private static Vector2 GetOffsetFromView(Vector2 position) =>
            position - (Vector2)Managers.Instance.Camera.CurrentCamera.transform.position;

        // 쉬는 AudioSource를 먼저 쓰고, 모두 재생 중이면 가장 먼저 시작한 소리를 끊는다.
        private AudioSource TakeSfxSource()
        {
            int index = PickSfxSourceIndex();
            _sfxStartTimes[index] = Time.unscaledTime;
            return _sfxSources[index];
        }

        private int PickSfxSourceIndex()
        {
            int oldest = 0;
            for (int i = 0; i < _sfxSources.Length; i++)
            {
                if (!_sfxSources[i].isPlaying) return i;
                if (_sfxStartTimes[i] < _sfxStartTimes[oldest]) oldest = i;
            }
            return oldest;
        }

        private static AudioClip PickClip(SoundCue cue) => cue.Clips[Random.Range(0, cue.Clips.Length)];

        private AudioSource CreateSource(bool loop)
        {
            AudioSource source = gameObject.AddComponent<AudioSource>();
            source.playOnAwake = false;
            source.loop = loop;
            return source;
        }
    }
}
