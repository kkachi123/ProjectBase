namespace ProjectRE
{
    using UnityEngine;

    /// <summary>맵에 고정된 보스 전투 구역의 월드 경계.</summary>
    public sealed class BossArena : MonoBehaviour
    {
        [SerializeField] private Rect _bounds = new(6f, -1f, 24f, 6f);

        public Rect Bounds => _bounds;

#if UNITY_EDITOR
        // 보스 배치 위치와 독립된 전투 구역을 표시한다.
        private void OnDrawGizmos()
        {
            Color previous = Gizmos.color;
            Gizmos.color = Color.yellow;
            Gizmos.DrawWireCube(_bounds.center, _bounds.size);
            Gizmos.color = previous;
        }
#endif
    }
}
