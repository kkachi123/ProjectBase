namespace ProjectRE
{
    using UniRx;
    using UnityEngine;

    /// <summary>교전 상태에 따라 카메라 추적 대상을 전투 구역과 Player 사이에서 전환한다.</summary>
    public sealed class BossArenaCamera : MonoBehaviour
    {
        [SerializeField] private BossEngagement _engagement;
        [SerializeField] private Transform _cameraAnchor;
        [SerializeField, Tooltip("고정 맵 Run 없이 실행하는 Scene의 카메라입니다.")]
        private CameraFollow2D _sceneFollow;

        private CameraFollow2D _follow;
        private Transform _previousTarget;

        /// <summary>교전 시작과 종료에 맞춰 추적 대상을 변경한다.</summary>
        private void OnEnable() =>
            _engagement.IsEngaged.TakeUntilDisable(this).Subscribe(SetLocked);

        /// <summary>맵이 내려갈 때 공유 카메라의 고정을 해제한다.</summary>
        private void OnDisable() => SetLocked(false);

        /// <summary>기존 보간과 흔들림을 유지하고 종료 시 현재 Player를 추적한다.</summary>
        private void SetLocked(bool locked)
        {
            if (locked)
            {
                _follow = _sceneFollow != null ? _sceneFollow : Managers.Instance.Camera.CurrentFollow;
                _previousTarget = _follow.Target;
                _follow.SetTarget(_cameraAnchor, false);
                return;
            }

            if (_follow == null || _follow.Target != _cameraAnchor)
                return;

            var target = _previousTarget;
            if (_sceneFollow == null && Managers.Instance != null)
            {
                var player = Managers.Instance.Player.CurrentPlayer;
                target = player != null ? player.transform : null;
            }
            _follow.SetTarget(target, false);
        }
    }
}
