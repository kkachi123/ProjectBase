namespace ProjectRE
{
    using System;
    using UnityEngine;

    /// <summary>화면 중앙에서 떨어진 거리로 소리의 크기와 좌우 비율을 계산한다.</summary>
    [Serializable]
    public sealed class SoundFalloff
    {
        [Tooltip("이 거리(유닛) 안에서는 원래 크기로 들립니다.")]
        [SerializeField, Min(0f)] private float _fullVolumeDistance = 4f;
        [Tooltip("이 거리(유닛)부터는 들리지 않습니다. 화면 좌우 끝은 약 9유닛입니다.")]
        [SerializeField, Min(0.1f)] private float _silentDistance = 16f;
        [Tooltip("좌우로 이만큼(유닛) 떨어지면 가장 많이 치우칩니다.")]
        [SerializeField, Min(0.1f)] private float _maxPanDistance = 9f;
        [Tooltip("가장 많이 치우쳤을 때의 좌우 비율입니다. 0이면 가운데, 1이면 한쪽에서만 들립니다.")]
        [SerializeField, Range(0f, 1f)] private float _maxPan = 0.5f;

        public float GetVolume(Vector2 offset) => Mathf.InverseLerp(_silentDistance, _fullVolumeDistance, offset.magnitude);

        public float GetPan(Vector2 offset) => Mathf.Clamp(offset.x / _maxPanDistance, -1f, 1f) * _maxPan;
    }
}
