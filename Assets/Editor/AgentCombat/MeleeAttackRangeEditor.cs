using ProjectRE;
using UnityEditor;
using UnityEngine;

internal interface IAttackRangeEditor
{
    void DrawFields(SerializedProperty attackData);
    bool DrawSceneHandles(SerializedProperty attackData);
}

internal sealed class MeleeAttackRangeEditor : IAttackRangeEditor
{
    private readonly AgentMeleeHitHandler2D _hitHandler;

    public MeleeAttackRangeEditor(AgentMeleeHitHandler2D hitHandler) => _hitHandler = hitHandler;

    public void DrawFields(SerializedProperty attackData)
    {
        EditorGUILayout.PropertyField(attackData.FindPropertyRelative(nameof(AttackData.offset)), new GUIContent("Offset"));
        EditorGUILayout.PropertyField(attackData.FindPropertyRelative(nameof(AttackData.size)), new GUIContent("Size"));
    }

    public bool DrawSceneHandles(SerializedProperty attackData)
    {
        if (_hitHandler == null) return false;

        SerializedProperty offset = attackData.FindPropertyRelative(nameof(AttackData.offset));
        SerializedProperty size = attackData.FindPropertyRelative(nameof(AttackData.size));
        var data = new AttackData { offset = offset.vector2Value, size = size.vector2Value };
        Transform origin = _hitHandler.transform;
        float facing = origin.localScale.x > 0f ? 1f : -1f;
        _hitHandler.GetHitBox(data, out Vector2 center, out Vector2 boxSize);
        var areaCenter = new Vector3(center.x, center.y, origin.position.z);

        using (new Handles.DrawingScope(Color.yellow))
            Handles.DrawWireCube(areaCenter, new Vector3(boxSize.x, boxSize.y, 0.1f));

        EditorGUI.BeginChangeCheck();
        Vector3 newCenter = Handles.FreeMoveHandle(areaCenter, 0.1f, Vector3.zero, Handles.RectangleHandleCap);
        bool centerChanged = EditorGUI.EndChangeCheck();
        if (centerChanged)
        {
            Vector3 delta = newCenter - origin.position;
            offset.vector2Value = new Vector2(delta.x * facing, delta.y);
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

        bool sizeChanged = boxSize != data.size;
        if (sizeChanged) size.vector2Value = boxSize;

        return centerChanged || sizeChanged;
    }
}
