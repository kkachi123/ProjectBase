namespace ProjectRE
{
    using System;
    using UnityEngine;

    /// <summary>목록의 위에서부터 진행 조건을 확인해 처음 만족한 대사를 고른다. 만족한 조건이 없으면 기본 대사를 쓴다.</summary>
    public sealed class ProgressDialogueSelector : DialogueSelector
    {
        [Serializable]
        private struct Entry
        {
            public ProgressCondition Condition;
            public DialogueDataSO Dialogue;
        }

        [SerializeField] private Entry[] _entries;
        [SerializeField] private DialogueDataSO _default;

        public override DialogueDataSO Select()
        {
            WorldState world = Managers.Instance.World;
            foreach (Entry entry in _entries)
                if (entry.Condition.IsMet(world))
                    return entry.Dialogue;

            return _default;
        }
    }
}
