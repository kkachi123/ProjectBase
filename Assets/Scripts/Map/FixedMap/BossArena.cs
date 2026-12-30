namespace ProjectRE
{
    using UnityEngine;

    /// <summary>맵에 고정된 보스 전투 구역의 월드 경계.</summary>
    public sealed class BossArena : MonoBehaviour
    {
        [SerializeField] private Rect _bounds = new(6f, -1f, 24f, 6f);

        [Tooltip("구역 양 끝에서 이만큼 더 들어와야 교전을 시작합니다. 구역이 화면보다 넓어 입구에서 보스가 보이지 않을 때 씁니다.")]
        [SerializeField, Min(0f)] private float _engageInset;

        public Rect Bounds => _bounds;
        public float EngageInset => _engageInset;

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
