namespace ProjectRE
{
    using UnityEngine;

    /// <summary>전투 구역 설정과 Player 진입·이동 경계 판정.</summary>
    public sealed class BossEncounter : MonoBehaviour
    {
        [Header("전투 구역")]
        [SerializeField, Tooltip("보스의 초기 위치에서 전투 구역 중심까지의 XY 오프셋입니다.")]
        private Vector2 _arenaOffset = new(0f, 2f);
        [SerializeField, Tooltip("교전 시작과 접근·점프 이동 경계에 사용하는 구역의 가로·세로 크기입니다.")]
        private Vector2 _arenaSize = new(12f, 6f);

        private Collider2D _body;
        private PlayerController _player;
        private Collider2D _playerBody;
        private Rect? _arena;

        internal Rect Arena => _arena ?? GetArena();
        internal bool HasLivingPlayer => _player != null && _player.isActiveAndEnabled && !_player.Health.IsDead.Value;
        internal Vector2 PlayerPosition => _player.transform.position;

        // 장벽을 닫기 전에 몸통 양쪽이 수평 경계를 통과했는지 확인한다.
        internal bool HasPlayerEnteredArena
        {
            get
            {
                Rect arena = Arena;
                Bounds bounds = _playerBody.bounds;
                return arena.Contains(PlayerPosition) && bounds.min.x >= arena.xMin && bounds.max.x <= arena.xMax;
            }
        }

        // 최초 Start 위치에 전투 구역 고정.
        internal void Initialize(Collider2D body)
        {
            _arena = GetArena();
            _body = body;
        }

        /// <summary>대상 교체 시 진입 판정에 사용할 몸통을 함께 연결한다.</summary>
        internal void BindPlayer(PlayerController player)
        {
            _player = player;
            _playerBody = player != null ? player.GetComponent<Collider2D>() : null;
        }

        /// <summary>보스 몸통이 전투 구역 안에 남도록 접근·도약의 X 목표를 제한한다.</summary>
        internal float ClampX(float x)
        {
            Rect arena = Arena;
            float halfWidth = _body.bounds.extents.x;
            return Mathf.Clamp(x, arena.xMin + halfWidth, arena.xMax - halfWidth);
        }

        private Rect GetArena() => new((Vector2)transform.position + _arenaOffset - _arenaSize * 0.5f, _arenaSize);

#if UNITY_EDITOR
        private void OnDrawGizmosSelected()
        {
            Rect arena = Arena;
            Color oldColor = Gizmos.color;
            Gizmos.color = Color.yellow;
            Gizmos.DrawWireCube(new Vector3(arena.center.x, arena.center.y, transform.position.z), arena.size);
            Gizmos.color = oldColor;
        }
#endif
    }
}
