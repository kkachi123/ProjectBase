using UnityEngine;
using UnityEditor;
using ProjectRE;

internal abstract class AgentAttackHandlerEditor : Editor
{
    public override void OnInspectorGUI()
    {
        base.OnInspectorGUI();

        if (targets.Length != 1 || target is not Component handler || !handler.TryGetComponent<AgentController>(out var controller))
            return;

        EditorGUILayout.Space();
        if (GUILayout.Button("Open Agent Combat Editor", GUILayout.Height(30)))
            AgentCombatEditor.OpenWithTarget(controller);
    }
}

[CustomEditor(typeof(PlayerAttackHandler), true)]
[CanEditMultipleObjects]
internal sealed class PlayerAttackHandlerEditor : AgentAttackHandlerEditor { }

[CustomEditor(typeof(GroundedMonsterAttackHandler), true)]
[CanEditMultipleObjects]
internal sealed class GroundedMonsterAttackHandlerEditor : AgentAttackHandlerEditor { }

[CustomEditor(typeof(FlyingMonsterAttackHandler), true)]
[CanEditMultipleObjects]
internal sealed class FlyingMonsterAttackHandlerEditor : AgentAttackHandlerEditor { }

[CustomEditor(typeof(DemonSlimeAttackHandler))]
[CanEditMultipleObjects]
internal sealed class DemonSlimeAttackHandlerEditor : AgentAttackHandlerEditor { }
