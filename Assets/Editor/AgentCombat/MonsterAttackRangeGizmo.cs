namespace ProjectRE.EditorTools
{
    using System.Collections.Generic;
    using UnityEditor;
    using UnityEngine;

    /// <summary>선택한 일반 몬스터의 공격별 시작 거리를 Scene에 표시한다.</summary>
    internal static class MonsterAttackRangeGizmo
    {
        /// <summary>지상 공격은 수평 거리로 고르므로 머리 위에 가로선으로 그린다.</summary>
        [DrawGizmo(GizmoType.Selected)]
        private static void DrawGrounded(GroundedMonsterAttackHandler handler, GizmoType _)
        {
            Vector3 center = handler.transform.position;
            center.y = handler.GetComponent<Collider2D>().bounds.max.y + 0.25f;
            float lineGap = HandleUtility.GetHandleSize(center) * 0.25f;

            Gizmos.color = Color.cyan;
            foreach (var (distance, label) in GetRanges(handler))
            {
                Vector3 offset = Vector3.right * distance;
                Gizmos.DrawLine(center - offset, center + offset);
                Handles.Label(center + offset, label);
                center.y += lineGap;
            }
        }

        /// <summary>비행 공격은 2D 거리로 고르므로 원으로 그린다.</summary>
        [DrawGizmo(GizmoType.Selected)]
        private static void DrawFlying(FlyingMonsterAttackHandler handler, GizmoType _)
        {
            Vector3 center = handler.transform.position;

            Handles.color = Color.cyan;
            foreach (var (distance, label) in GetRanges(handler))
            {
                Handles.DrawWireDisc(center, Vector3.forward, distance);
                Handles.Label(center + Vector3.up * distance, label);
            }
        }

        // 장착한 원본에 저장된 시작 거리와 표시 문구.
        private static IEnumerable<(float Distance, string Label)> GetRanges(IAttackLoadoutSource loadout)
        {
            foreach (var (asset, label) in loadout.GetEquippedAttacks())
            {
                float distance = ((MonsterAttackSO)asset).MaxAttackDistance;
                yield return (distance, $"{label} ≤ {distance:0.##}");
            }
        }
    }
}
