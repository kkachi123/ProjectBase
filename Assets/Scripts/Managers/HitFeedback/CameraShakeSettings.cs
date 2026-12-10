namespace ProjectRE
{
    using System;
    using UnityEngine;

    /// <summary>화면 흔들림 한 번의 세기와 시간.</summary>
    [Serializable]
    public struct CameraShakeSettings
    {
        [Tooltip("최대 흔들림 거리(월드 단위)입니다.")]
        [Min(0f)] public float amplitude;
        [Tooltip("흔들림이 줄어들어 멈출 때까지의 실제 시간(초)입니다.")]
        [Min(0f)] public float duration;
    }
}
