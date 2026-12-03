using UnityEngine;
using UnityEditor;
using ProjectRE;

[CustomEditor(typeof(AgentController), true)]
[CanEditMultipleObjects]
public class AgentControllerEditor : Editor
{
    public override void OnInspectorGUI()
    {
        base.OnInspectorGUI();

        if (targets.Length != 1 || target is not AgentController controller || !controller.TryGetComponent<IAttackLoadoutSource>(out _))
            return;

        EditorGUILayout.Space();
        if (GUILayout.Button("Open Agent Combat Editor", GUILayout.Height(30)))
            AgentCombatEditor.OpenWithTarget(controller);
    }
}
