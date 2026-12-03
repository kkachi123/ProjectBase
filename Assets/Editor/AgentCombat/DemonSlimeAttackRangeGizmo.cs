using ProjectRE;
using UnityEditor;
using UnityEngine;

internal static class DemonSlimeAttackRangeGizmo
{
    [DrawGizmo(GizmoType.Selected)]
    private static void Draw(DemonSlimeAttackHandler attack, GizmoType _)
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
