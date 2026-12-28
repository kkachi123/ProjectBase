namespace ProjectRE
{
    using UniRx;
    using UnityEngine;

    /// <summary>Player 추적 범위를 전투 구역과 맵 전체 사이에서 전환한다.</summary>
    public sealed class BossArenaCamera : MonoBehaviour
    {
        [SerializeField] private BossEngagement _engagement;
        [SerializeField] private BossArena _arena;
        [SerializeField] private BossArenaBarriers _barriers;
        [SerializeField] private MapRoot _map;
        [SerializeField] private float _centerY = 2.5f;
        [SerializeField, Min(0f)] private float _introDuration;
        [SerializeField] private float _introCenterX;

        private CameraFollow2D _follow;
        private System.IDisposable _intro;

        /// <summary>교전 상태에 맞춰 카메라 경계를 갱신한다.</summary>
        private void OnEnable()
        {
            _engagement.IsEngaged.TakeUntilDisable(this).Subscribe(SetEngaged);
            _engagement.Engaged += ShowIntro;
        }

        /// <summary>교전 도중 맵이 내려가면 기존 카메라 경계를 복구한다.</summary>
        private void OnDisable()
        {
            _engagement.Engaged -= ShowIntro;
            RestoreBounds();
        }

        /// <summary>양쪽 장벽까지 화면에 담고 수직 추적을 고정한다.</summary>
        private void SetEngaged(bool engaged)
        {
            if (!engaged)
            {
                RestoreBounds();
                return;
            }

            _follow = Managers.Instance.Camera.CurrentFollow;
            FollowPlayer();
        }

        /// <summary>첫 교전에만 두 캐릭터를 함께 비춘 뒤 기존 보간으로 추적을 재개한다.</summary>
        private void ShowIntro()
        {
            if (_introDuration <= 0f) return;

            _follow.SetBounds(new Rect(_introCenterX, _centerY, 0f, 0f));
            _intro = Observable.Timer(System.TimeSpan.FromSeconds(_introDuration))
                .Subscribe(_ => FollowPlayer());
        }

        /// <summary>장벽 외곽까지 Player를 수평 추적한다.</summary>
        private void FollowPlayer()
        {
            Rect area = _arena.Bounds;
            _follow.SetBounds(Rect.MinMaxRect(area.xMin - _barriers.LeftWidth, _centerY,
                area.xMax + _barriers.RightWidth, _centerY));
        }

        /// <summary>이 구역이 제한한 카메라를 맵 경계로 되돌린다.</summary>
        private void RestoreBounds()
        {
            if (_follow == null)
                return;

            _intro?.Dispose();
            _follow.SetBounds(_map.CameraBounds);
            _follow = null;
        }
    }
}
