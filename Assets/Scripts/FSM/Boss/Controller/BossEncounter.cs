namespace ProjectRE
{
    using UnityEngine;

    /// <summary>Player의 전투 구역 진입과 보스 이동 경계 판정.</summary>
    public sealed class BossEncounter : MonoBehaviour
    {
        [SerializeField] private BossArena _arena;

        private Collider2D _body;
        private PlayerController _player;
        private Collider2D _playerBody;

        internal bool HasLivingPlayer => _player != null && _player.isActiveAndEnabled && !_player.Health.IsDead.Value;
        internal Vector2 PlayerPosition => _player.transform.position;

        // 장벽을 닫기 전에 몸통 양쪽이 교전 시작 경계를 통과했는지 확인한다.
        internal bool HasPlayerEnteredArena
        {
            get
            {
                Rect arena = _arena.Bounds;
                Bounds bounds = _playerBody.bounds;
                return arena.Contains(PlayerPosition) && bounds.min.x >= arena.xMin + _arena.EngageInset
                    && bounds.max.x <= arena.xMax - _arena.EngageInset;
            }
        }

        // 이동 경계 판정에 사용할 보스 몸통을 연결한다.
        internal void Initialize(Collider2D body) => _body = body;

        /// <summary>대상 교체 시 진입 판정에 사용할 몸통을 함께 연결한다.</summary>
        internal void BindPlayer(PlayerController player)
        {
            _player = player;
            _playerBody = player != null ? player.GetComponent<Collider2D>() : null;
        }

        internal float MinX => _arena.Bounds.xMin + _body.bounds.extents.x;
        internal float MaxX => _arena.Bounds.xMax - _body.bounds.extents.x;

        // 몸통이 양쪽 장벽 안에 남도록 도약 목표를 제한한다.
        internal float ClampX(float x) => Mathf.Clamp(x, MinX, MaxX);
    }
}
