namespace ProjectRE
{
    using UnityEngine;

    /// <summary>공격 경로·범위와 전조 진행 표시.</summary>
    [RequireComponent(typeof(LineRenderer))]
    public class AttackRangeIndicator2D : MonoBehaviour
    {
        [SerializeField] private LineRenderer _fill;
        [SerializeField, Range(0f, 1f)] private float _fillProgress;

        private LineRenderer _line;
        private readonly Vector3[] _points = new Vector3[5];
        private Vector2 _fillCenter;
        private Vector2 _fillSize;
        private bool _showFill;

        private void Awake()
        {
            _line = GetComponent<LineRenderer>();
            _line.useWorldSpace = true;
            Hide();
        }

        private void LateUpdate()
        {
            if (!_showFill)
                return;

            float progress = Mathf.Clamp01(_fillProgress);
            _fill.enabled = progress > 0f;
            Vector2 halfWidth = Vector2.right * (_fillSize.x * progress * 0.5f);
            _fill.widthMultiplier = _fillSize.y * progress;
            _fill.SetPosition(0, _fillCenter - halfWidth);
            _fill.SetPosition(1, _fillCenter + halfWidth);
        }

        // 돌진 경로의 양쪽 경계 표시.
        public void ShowCorridor(Vector2 start, Vector2 end, float radius)
        {
            Vector2 direction = (end - start).normalized;
            Vector2 side = new Vector2(-direction.y, direction.x) * radius;
            ShowQuad(start + side, end + side, end - side, start - side);
        }

        // 방향을 반영한 사각형 표시.
        public void ShowBox(Vector2 center, Vector2 size, float angle)
        {
            Quaternion rotation = Quaternion.Euler(0f, 0f, angle);
            Vector2 x = rotation * new Vector2(size.x * 0.5f, 0f);
            Vector2 y = rotation * new Vector2(0f, size.y * 0.5f);
            ShowQuad(center - x - y, center + x - y, center + x + y, center - x + y);
        }

        // 채움의 진행도는 공격 Clip에서 타격 Event 시점에 맞춰 지정한다.
        public void ShowProgressBox(Vector2 center, Vector2 size)
        {
            ShowBox(center, size, 0f);
            _fillCenter = center;
            _fillSize = size;
            _fillProgress = 0f;
            _showFill = _fill != null;
        }

        public void ShowAimLine(Vector2 start, Vector2 end)
        {
            HideFill();
            _line.enabled = true;
            _line.positionCount = 2;
            _line.SetPosition(0, start);
            _line.SetPosition(1, end);
        }

        public void Hide()
        {
            _line.enabled = false;
            HideFill();
        }

        private void ShowQuad(Vector2 a, Vector2 b, Vector2 c, Vector2 d)
        {
            HideFill();
            _points[0] = a; _points[1] = b; _points[2] = c; _points[3] = d; _points[4] = a;
            _line.enabled = true;
            _line.positionCount = _points.Length;
            _line.SetPositions(_points);
        }

        private void HideFill()
        {
            _showFill = false;
            if (_fill != null)
                _fill.enabled = false;
        }
    }
}
