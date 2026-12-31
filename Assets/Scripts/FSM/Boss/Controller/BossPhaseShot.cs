namespace ProjectRE
{
    using System;
    using UnityEngine;

    /// <summary>페이즈가 바뀌는 동안 카메라로 보스를 비춘다.</summary>
    [RequireComponent(typeof(BossController), typeof(BossEngagement))]
    public sealed class BossPhaseShot : MonoBehaviour
    {
        [SerializeField, Tooltip("전환 모션과 길이를 맞춘 카메라 연출입니다.")]
        private CameraFocusShot _shot;

        private BossController _controller;
        private BossEngagement _engagement;

        private void Awake()
        {
            _controller = GetComponent<BossController>();
            _engagement = GetComponent<BossEngagement>();
        }

        private void OnEnable() => _controller.StateChanged += OnStateChanged;
        private void OnDisable() => _controller.StateChanged -= OnStateChanged;

        // 그로기 도중 Player가 죽어도 페이즈는 바뀌므로, 교전 중일 때만 비춘다.
        private void OnStateChanged(Type state)
        {
            if (state == typeof(BossPhaseChangeState) && _engagement.IsEngaged.Value)
                _shot.Play();
        }
    }
}
