namespace ProjectRE
{
    using UniRx;
    using UnityEngine;

    /// <summary>Player 추적 범위를 전투 구역과 맵 전체 사이에서 전환한다.</summary>
    public sealed class BossArenaCamera : MonoBehaviour
    {
        [SerializeField] private BossArenaLock _lock;
        [SerializeField] private BossArena _arena;
        [SerializeField] private BossArenaBarriers _barriers;
        [SerializeField] private MapRoot _map;
        [SerializeField] private float _centerY = 2.5f;

        private CameraFollow2D _follow;

        /// <summary>잠금 상태에 맞춰 카메라 경계를 갱신한다.</summary>
        private void OnEnable() =>
            _lock.IsLocked.TakeUntilDisable(this).Subscribe(SetLocked);

        /// <summary>잠긴 채 맵이 내려가면 기존 카메라 경계를 복구한다.</summary>
        private void OnDisable() => RestoreBounds();

        /// <summary>양쪽 장벽까지 화면에 담고 수직 추적을 고정한다.</summary>
        private void SetLocked(bool locked)
        {
            if (!locked)
            {
                RestoreBounds();
                return;
            }

            _follow = Managers.Instance.Camera.CurrentFollow;
            Rect area = _arena.Bounds;
            _follow.SetBounds(Rect.MinMaxRect(area.xMin - _barriers.LeftWidth, _centerY,
                area.xMax + _barriers.RightWidth, _centerY));
        }

        /// <summary>이 구역이 제한한 카메라를 맵 경계로 되돌린다.</summary>
        private void RestoreBounds()
        {
            if (_follow == null)
                return;

            _follow.SetBounds(_map.CameraBounds);
            _follow = null;
        }
    }
}
