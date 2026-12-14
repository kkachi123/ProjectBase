namespace ProjectRE
{
    using System;
    using UnityEditor;
    using UnityEngine;
    using Object = UnityEngine.Object;

    /// <summary>숨긴 AudioSource 하나로 편집 모드에서 클립을 재생·정지한다.</summary>
    public sealed class EditorSoundPreview : IDisposable
    {
        private AudioSource _source;

        /// <summary>지금 재생 중인 클립. 재생 중이 아니면 null.</summary>
        public AudioClip PlayingClip => _source != null && _source.isPlaying ? _source.clip : null;

        /// <summary>재생 중인 소리를 멈추고 새 클립을 지정 음량으로 재생한다.</summary>
        public void Play(AudioClip clip, float volume)
        {
            if (_source == null)
            {
                GameObject owner = EditorUtility.CreateGameObjectWithHideFlags(
                    "SoundCuePreview", HideFlags.HideAndDontSave, typeof(AudioSource));
                _source = owner.GetComponent<AudioSource>();
                _source.playOnAwake = false;
            }

            _source.Stop();
            _source.clip = clip;
            _source.volume = volume;
            _source.Play();
        }

        public void Stop()
        {
            if (_source != null) _source.Stop();
        }

        /// <summary>창이 닫히거나 도메인이 다시 로드되기 전에 숨긴 오브젝트를 지운다.</summary>
        public void Dispose()
        {
            if (_source != null) Object.DestroyImmediate(_source.gameObject);
            _source = null;
        }
    }
}
