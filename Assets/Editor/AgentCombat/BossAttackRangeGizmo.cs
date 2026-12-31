namespace ProjectRE.EditorTools
{
    using System.Linq;
    using UnityEditor;
    using UnityEngine;

    internal static class BossAttackRangeGizmo
    {
        /// <summary>선택한 보스의 거리 경계와 구간별 시작 패턴을 표시한다.</summary>
        [DrawGizmo(GizmoType.Selected)]
        private static void Draw(BossAttackHandler attack, GizmoType _)
        {
            if (!attack.TryGetComponent<Collider2D>(out var body)) return;

            Color oldColor = Gizmos.color;
            Gizmos.color = Color.cyan;
            Vector3 center = attack.transform.position;
            center.y = body.bounds.max.y + 0.25f;
            float handleSize = HandleUtility.GetHandleSize(center);
            DrawBand(attack, BossAttackRange.Close, center, attack.CloseDistance);
            center.y += handleSize * 0.25f;
            DrawBand(attack, BossAttackRange.Middle, center, attack.MiddleDistance);
            center.y += handleSize * 0.25f;
            DrawBand(attack, BossAttackRange.Far, center, attack.MiddleDistance);
            Gizmos.color = oldColor;
        }

        // 원거리는 상한선 없이 중거리 경계 바깥의 패턴만 표기한다.
        private static void DrawBand(BossAttackHandler attack, BossAttackRange range, Vector3 center, float boundary)
        {
            Vector3 offset = Vector3.right * boundary;
            if (range != BossAttackRange.Far)
                Gizmos.DrawLine(center - offset, center + offset);

            var labels = attack.GetAttackRanges().Where(item => (item.Ranges & range) != 0).Select(item => item.Label);
            string limit = range == BossAttackRange.Far ? ">" : "≤";
            Handles.Label(center + offset, $"{range} {limit} {boundary:0.##}  {string.Join(", ", labels)}");
        }
    }
}
