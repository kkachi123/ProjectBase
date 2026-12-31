namespace ProjectRE.EditorTools
{
    using System;
    using UnityEditor;

    /// <summary>공격 SO에서 타격 목록을 뺀 나머지 설정의 입력란을 그린다.</summary>
    internal static class AttackSettingsFields
    {
        public static void Draw(SerializedObject attack)
        {
            SerializedProperty property = attack.GetIterator();
            property.NextVisible(true);
            // 첫 항목은 스크립트 참조라 건너뛴다.
            while (property.NextVisible(false))
            {
                if (!IsHitData(property))
                    EditorGUILayout.PropertyField(property, true);
            }
        }

        // 타격 목록은 항목별 입력란에서 따로 편집한다.
        private static bool IsHitData(SerializedProperty property) =>
            AgentAttackSO.HitsPropertyPath.StartsWith(property.propertyPath + ".", StringComparison.Ordinal);
    }
}
