namespace ProjectRE
{
    using DG.Tweening;
    using UnityEngine;

    /// <summary>공격 경로·범위와 전조 진행 표시.</summary>
    [RequireComponent(typeof(LineRenderer))]
    public class AttackRangeIndicator2D : MonoBehaviour
    {
        [SerializeField] private LineRenderer _fill;

        private LineRenderer _line;
        private readonly Vector3[] _points = new Vector3[5];
        private Tween _fillTween;

        // 외곽선 렌더러를 월드 좌표 모드로 초기화하고 표시를 숨긴다.
        private void Awake()
        {
            _line = GetComponent<LineRenderer>();
            _line.useWorldSpace = true;
            Hide();
        }

        // 표시가 비활성화되면 외곽선과 트윈을 정리한다.
        private void OnDisable() => Hide();

        // 사각형 외곽선을 표시하고 지정된 시간 동안 중앙부터 채운다.
        public void ShowProgressBox(Vector2 center, Vector2 size, float duration)
        {
            HideFill();
            DrawBox(center, size);
            if (_fill == null)
                return;

            _fillTween = DOTween.To(progress => ApplyFillProgress(center, size, progress), 0f, 1f, duration)
                .SetEase(Ease.Linear)
                .OnKill(() => _fillTween = null);
        }

        // 사각형 외곽선과 내부 전체를 즉시 표시한다.
        public void ShowFilledBox(Vector2 center, Vector2 size)
        {
            HideFill();
            DrawBox(center, size);
            if (_fill == null)
                return;

            UpdateFill(center, size);
            _fill.enabled = true;
        }

        // 외곽선과 채움을 모두 숨긴다.
        public void Hide()
        {
            _line.enabled = false;
            HideFill();
        }

        // 중심과 크기로 닫힌 사각형 외곽선을 그린다.
        private void DrawBox(Vector2 center, Vector2 size)
        {
            Vector2 min = center - size * 0.5f;
            Vector2 max = center + size * 0.5f;
            _points[0] = min;
            _points[1] = new Vector2(max.x, min.y);
            _points[2] = max;
            _points[3] = new Vector2(min.x, max.y);
            _points[4] = min;
            _line.enabled = true;
            _line.positionCount = _points.Length;
            _line.SetPositions(_points);
        }

        // 진행률에 맞춰 채움의 길이와 두께를 중심 기준으로 늘린다.
        private void ApplyFillProgress(Vector2 center, Vector2 size, float progress)
        {
            _fill.enabled = progress > 0f;
            UpdateFill(center, size * progress);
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
            _fillTween?.Kill();
            if (_fill != null)
                _fill.enabled = false;
        }
    }
}
