namespace ProjectRE.EditorTools
{
    using UnityEditor;
    using UnityEngine;

    internal static class BoxAttackRangeEditor
    {
        public static void DrawFields(SerializedProperty attackData)
        {
            EditorGUILayout.PropertyField(attackData.FindPropertyRelative(nameof(AttackHitData.offset)), new GUIContent("Offset"));
            EditorGUILayout.PropertyField(attackData.FindPropertyRelative(nameof(AttackHitData.size)), new GUIContent("Size"));
        }

        public static bool DrawSceneHandles(Transform origin, AttackBoxOffsetMode mode, SerializedProperty attackData)
        {
            SerializedProperty offset = attackData.FindPropertyRelative(nameof(AttackHitData.offset));
            SerializedProperty size = attackData.FindPropertyRelative(nameof(AttackHitData.size));
            Vector2 facing = new Vector2(origin.localScale.x, 0f);
            var pose = AttackBoxGeometry2D.GetPose(origin.position, offset.vector2Value, facing, mode);
            Vector2 boxSize = size.vector2Value;
            var areaCenter = new Vector3(pose.Center.x, pose.Center.y, origin.position.z);

            using (new Handles.DrawingScope(Color.yellow))
                Handles.DrawWireCube(areaCenter, new Vector3(boxSize.x, boxSize.y, 0.1f));

            EditorGUI.BeginChangeCheck();
            Vector3 newCenter = Handles.FreeMoveHandle(areaCenter, 0.1f, Vector3.zero, Handles.RectangleHandleCap);
            bool centerChanged = EditorGUI.EndChangeCheck();
            if (centerChanged)
            {
                Vector2 delta = newCenter - origin.position;
                offset.vector2Value = new Vector2(Vector2.Dot(delta, pose.OffsetX), Vector2.Dot(delta, pose.OffsetY));
            }

            using (new Handles.DrawingScope(Color.white))
            {
                EditorGUI.BeginChangeCheck();
                Vector3 rightPoint = areaCenter + Vector3.right * boxSize.x * 0.5f;
                Vector3 newRight = Handles.Slider(rightPoint, Vector3.right, 0.05f, Handles.DotHandleCap, 0f);
                if (EditorGUI.EndChangeCheck())
                    boxSize.x = Mathf.Max(0.1f, (newRight.x - areaCenter.x) * 2f);

                EditorGUI.BeginChangeCheck();
                Vector3 topPoint = areaCenter + Vector3.up * boxSize.y * 0.5f;
                Vector3 newTop = Handles.Slider(topPoint, Vector3.up, 0.05f, Handles.DotHandleCap, 0f);
                if (EditorGUI.EndChangeCheck())
                    boxSize.y = Mathf.Max(0.1f, (newTop.y - areaCenter.y) * 2f);
            }

            bool sizeChanged = boxSize != size.vector2Value;
            if (sizeChanged) size.vector2Value = boxSize;

            return centerChanged || sizeChanged;
        }
    }
}
