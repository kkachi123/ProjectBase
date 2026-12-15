using ProjectRE;
using UnityEditor;
using UnityEngine;

internal static class BossAttackRangeGizmo
{
    /// <summary>선택한 보스의 패턴별 최대 시작 거리를 수평선으로 표시한다.</summary>
    [DrawGizmo(GizmoType.Selected)]
    private static void Draw(BossAttackHandler attack, GizmoType _)
    {
        if (!attack.TryGetComponent<Collider2D>(out var body)) return;

        Color oldColor = Gizmos.color;
        Gizmos.color = Color.cyan;
        Vector3 center = attack.transform.position;
        center.y = body.bounds.max.y + 0.25f;
        float handleSize = HandleUtility.GetHandleSize(center);
        foreach (var (label, maxDistance) in attack.GetAttackRanges())
        {
            Vector3 offset = Vector3.right * maxDistance;
            Gizmos.DrawLine(center - offset, center + offset);
            Handles.Label(center + offset + Vector3.right * (handleSize * 0.08f), $"{label} {maxDistance:0.##}");
            center.y += handleSize * 0.25f;
        }
        Gizmos.color = oldColor;
    }
}
