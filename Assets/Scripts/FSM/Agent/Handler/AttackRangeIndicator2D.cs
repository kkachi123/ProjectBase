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

        // 외곽선 렌더러를 월드 좌표 모드로 초기화하고 표시를 숨긴다.
        private void Awake()
        {
            _line = GetComponent<LineRenderer>();
            _line.useWorldSpace = true;
            Hide();
        }

        // 공격 클립의 진행도에 맞춰 채움 크기를 갱신한다.
        private void LateUpdate()
        {
            if (!_showFill)
                return;

            float progress = Mathf.Clamp01(_fillProgress);
            _fill.enabled = progress > 0f;
            UpdateFill(_fillCenter, _fillSize * progress);
        }

        // 시작점과 끝점 사이에 돌진 반경을 반영한 경로를 표시한다.
        public void ShowCorridor(Vector2 start, Vector2 end, float radius)
        {
            Vector2 direction = (end - start).normalized;
            Vector2 side = new Vector2(-direction.y, direction.x) * radius;
            ShowQuad(start + side, end + side, end - side, start - side);
        }

        // 전달받은 각도만큼 회전한 사각형 외곽선을 표시한다.
        public void ShowBox(Vector2 center, Vector2 size, float angle)
        {
            Quaternion rotation = Quaternion.Euler(0f, 0f, angle);
            Vector2 x = rotation * new Vector2(size.x * 0.5f, 0f);
            Vector2 y = rotation * new Vector2(0f, size.y * 0.5f);
            ShowQuad(center - x - y, center + x - y, center + x + y, center - x + y);
        }

        // 사각형 외곽선을 표시하고 공격 클립에서 제어하는 채움을 준비한다.
        public void ShowProgressBox(Vector2 center, Vector2 size)
        {
            bool wasShowingFill = _showFill;
            ShowBox(center, size, 0f);
            _fillCenter = center;
            _fillSize = size;
            if (!wasShowingFill)
                _fillProgress = 0f;
            _showFill = _fill != null;
        }

        // 사각형 외곽선과 내부 전체를 즉시 표시한다.
        public void ShowFilledBox(Vector2 center, Vector2 size)
        {
            ShowBox(center, size, 0f);
            if (_fill == null)
                return;

            UpdateFill(center, size);
            _fill.enabled = true;
        }

        // 시작점에서 끝점까지 조준선을 표시한다.
        public void ShowAimLine(Vector2 start, Vector2 end)
        {
            HideFill();
            _line.enabled = true;
            _line.positionCount = 2;
            _line.SetPosition(0, start);
            _line.SetPosition(1, end);
        }

        // 외곽선과 채움을 모두 숨긴다.
        public void Hide()
        {
            _line.enabled = false;
            HideFill();
        }

        // 네 꼭짓점을 닫힌 외곽선으로 연결한다.
        private void ShowQuad(Vector2 a, Vector2 b, Vector2 c, Vector2 d)
        {
            HideFill();
            _points[0] = a; _points[1] = b; _points[2] = c; _points[3] = d; _points[4] = a;
            _line.enabled = true;
            _line.positionCount = _points.Length;
            _line.SetPositions(_points);
        }

        // 채움 렌더러의 길이와 두께를 지정된 사각형 크기에 맞춘다.
        private void UpdateFill(Vector2 center, Vector2 size)
        {
            Vector2 halfWidth = Vector2.right * (size.x * 0.5f);
            _fill.widthMultiplier = size.y;
            _fill.SetPosition(0, center - halfWidth);
            _fill.SetPosition(1, center + halfWidth);
        }

        // 채움을 숨기고 진행도 갱신을 종료한다.
        private void HideFill()
        {
            _showFill = false;
            if (_fill != null)
                _fill.enabled = false;
        }
    }
}
