namespace ProjectRE.EditorTools
{
    using System;
    using UnityEditor;

    /// <summary>고른 공격 원본의 저장 전 입력값을 보관하고 저장하거나 다시 불러온다.</summary>
    internal sealed class AttackDraft : IDisposable
    {
        private readonly int _hitIndex;

        public AttackDraft(AgentAttackSO asset, int hitIndex)
        {
            Asset = new SerializedObject(asset);
            _hitIndex = hitIndex;
            Load();
        }

        public SerializedObject Asset { get; }
        /// <summary>편집할 타격 항목. 타격이 없는 공격은 비어 있다.</summary>
        public SerializedProperty Hit { get; private set; }
        /// <summary>창을 열어 둔 채 원본 에셋을 지웠는지 구분한다.</summary>
        public bool HasAsset => Asset.targetObject != null;
        public bool HasUnsavedInput => HasAsset && Asset.hasModifiedProperties;

        /// <summary>입력값을 버리고 원본의 값을 다시 읽는다.</summary>
        public void Load()
        {
            Hit = null;
            if (!HasAsset) return;

            Asset.Update();
            SerializedProperty hits = Asset.FindProperty(AgentAttackSO.HitsPropertyPath);
            if (_hitIndex < hits.arraySize)
                Hit = hits.GetArrayElementAtIndex(_hitIndex);
        }

        /// <summary>한 번의 저장을 하나의 Undo 단계로 기록한다.</summary>
        public void Save()
        {
            if (!HasUnsavedInput) return;

            Undo.IncrementCurrentGroup();
            Undo.SetCurrentGroupName("Save Attack Settings");
            if (Asset.ApplyModifiedProperties())
                AssetDatabase.SaveAssetIfDirty(Asset.targetObject);
            Load();
        }

        public void Dispose() => Asset.Dispose();
    }
}
