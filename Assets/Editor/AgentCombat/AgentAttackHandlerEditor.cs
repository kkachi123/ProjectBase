using UnityEngine;
using UnityEditor;
using ProjectRE;

[CustomEditor(typeof(AgentAttackHandler), true)]
[CanEditMultipleObjects]
internal sealed class AgentAttackHandlerEditor : Editor
{
    public override void OnInspectorGUI()
    {
        base.OnInspectorGUI();

        if (targets.Length != 1 || target is not AgentAttackHandler handler || !handler.TryGetComponent<AgentController>(out var controller))
            return;

        EditorGUILayout.Space();
        if (GUILayout.Button("Open Agent Combat Editor", GUILayout.Height(30)))
            AgentCombatEditor.OpenWithTarget(controller);
    }
}
