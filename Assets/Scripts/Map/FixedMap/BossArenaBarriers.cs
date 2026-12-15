namespace ProjectRE
{
    using UniRx;
    using UnityEngine;

    /// <summary>교전 중 전투 구역 양쪽에 장벽을 표시하고 이동을 막는다.</summary>
    public sealed class BossArenaBarriers : MonoBehaviour
    {
        [SerializeField] private BossEncounter _encounter;
        [SerializeField] private BossEngagement _engagement;
        [SerializeField] private BoxCollider2D _left;
        [SerializeField] private BoxCollider2D _right;

        /// <summary>현재 교전 상태부터 장벽의 표시와 충돌을 함께 전환한다.</summary>
        private void OnEnable() =>
            _engagement.IsEngaged.TakeUntilDisable(this).Subscribe(SetClosed);

        /// <summary>닫을 때 두 장벽의 안쪽 면을 보스 초기 위치 기준 경계에 맞춘다.</summary>
        private void SetClosed(bool closed)
        {
            if (closed)
            {
                Rect arena = _encounter.Arena;
                Place(_left, arena.xMin, arena.center.y, -1f);
                Place(_right, arena.xMax, arena.center.y, 1f);
            }

            _left.gameObject.SetActive(closed);
            _right.gameObject.SetActive(closed);
        }

        /// <summary>장벽 두께가 구역 바깥으로 향하도록 중심을 배치한다.</summary>
        private static void Place(BoxCollider2D wall, float edge, float y, float side)
        {
            float halfWidth = wall.size.x * wall.transform.lossyScale.x * 0.5f;
            wall.transform.position = new Vector3(edge + side * halfWidth, y, wall.transform.position.z);
        }
    }
}
