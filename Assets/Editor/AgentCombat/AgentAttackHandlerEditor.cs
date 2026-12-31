namespace ProjectRE.EditorTools
{
    using UnityEngine;
    using UnityEditor;

    /// <summary>모든 파생 공격 Handler에 공통 Inspector와 Combat Editor 진입 버튼을 제공한다.</summary>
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
}
