namespace ProjectRE
{
    using UnityEngine;

    /// <summary>두 검기의 이동 경로를 서로 분리된 띠로 표시한다.</summary>
    [RequireComponent(typeof(LineRenderer))]
    public class AttackRangeIndicator2D : MonoBehaviour
    {
        [SerializeField] private LineRenderer _fill;
        private LineRenderer _line;

        // 기존 두 렌더러를 연결하고 첫 경고 전까지 숨긴다.
        private void Awake()
        {
            _line = GetComponent<LineRenderer>();
            Hide();
        }

        // 비활성화 시 남은 경고를 거둔다.
        private void OnDisable() => Hide();

        // 두 경로를 같은 프레임에 표시한다.
        public void ShowPaths(Rect first, Rect second)
        {
            DrawPath(_line, first);
            DrawPath(_fill, second);
        }

        // 경로의 폭과 높이에 맞춰 수평 띠를 그린다.
        private static void DrawPath(LineRenderer line, Rect path)
        {
            line.widthMultiplier = path.height;
            line.SetPosition(0, new Vector2(path.xMin, path.center.y));
            line.SetPosition(1, new Vector2(path.xMax, path.center.y));
            line.enabled = true;
        }

        // 발사 또는 취소 시 두 경로를 함께 숨긴다.
        public void Hide()
        {
            _line.enabled = false;
            _fill.enabled = false;
        }
    }
}
