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

        // 장벽을 닫기 전에 몸통 양쪽이 수평 경계를 통과했는지 확인한다.
        internal bool HasPlayerEnteredArena
        {
            get
            {
                Rect arena = _arena.Bounds;
                Bounds bounds = _playerBody.bounds;
                return arena.Contains(PlayerPosition) && bounds.min.x >= arena.xMin && bounds.max.x <= arena.xMax;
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

        /// <summary>보스 몸통이 전투 구역 안에 남도록 접근·도약의 X 목표를 제한한다.</summary>
        internal float ClampX(float x)
        {
            Rect arena = _arena.Bounds;
            float halfWidth = _body.bounds.extents.x;
            return Mathf.Clamp(x, arena.xMin + halfWidth, arena.xMax - halfWidth);
        }
    }
}
