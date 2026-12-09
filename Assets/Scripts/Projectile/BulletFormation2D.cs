namespace ProjectRE
{
    using UnityEngine;

    /// <summary>두 기준점 사이 반원 위의 탄환 배치 좌표를 계산하고 지형 밖으로 나가지 않게 제한한다.</summary>
    internal sealed class BulletFormation2D
    {
        private readonly Transform _root;
        private readonly Transform _first;
        private readonly Transform _last;

        public BulletFormation2D(Transform root, Transform first, Transform last)
        {
            _root = root;
            _first = first;
            _last = last;
        }

        /// <summary>index번째 탄환의 출발·도착 위치를 기준 Transform의 로컬 좌표로 반환한다.</summary>
        public (Vector3 Start, Vector3 End) GetSlot(int index, int count, float arcHeight, float radius, LayerMask obstacles)
        {
            Vector3 first = _root.InverseTransformPoint(_first.position);
            Vector3 last = _root.InverseTransformPoint(_last.position);
            float step = count == 1 ? 0.5f : (float)index / (count - 1);
            float angle = Mathf.PI * step;
            float across = (1f - Mathf.Cos(angle)) * 0.5f;
            Vector3 end = Vector3.Lerp(first, last, across) + Vector3.up * (Mathf.Sin(angle) * arcHeight);
            Vector3 start = step <= 0.5f ? first : last;
            return (KeepInsideWall(start, radius, obstacles), KeepInsideWall(end, radius, obstacles));
        }

        // 기준점과 몸통 중심 사이에 지형이 있으면 탄환의 외곽이 벽 앞에 남도록 제한한다.
        private Vector3 KeepInsideWall(Vector3 localPoint, float radius, LayerMask obstacles)
        {
            Vector3 worldPoint = _root.TransformPoint(localPoint);
            float centerX = _root.position.x;
            float deltaX = worldPoint.x - centerX;
            Vector2 direction = Vector2.right * Mathf.Sign(deltaX);
            var hit = Physics2D.CircleCast(new Vector2(centerX, worldPoint.y), radius, direction, Mathf.Abs(deltaX), obstacles);
            if (hit.collider != null)
                worldPoint.x = centerX + direction.x * Mathf.Max(0f, hit.distance - 0.01f);
            return _root.InverseTransformPoint(worldPoint);
        }
    }
}
