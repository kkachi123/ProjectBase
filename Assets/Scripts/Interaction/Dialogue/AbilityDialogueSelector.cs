namespace ProjectRE
{
    using UnityEngine;

    /// <summary>지정한 능력의 해금 여부에 따라 해금 전·후 대사를 고른다.</summary>
    public class AbilityDialogueSelector : DialogueSelector
    {
        [SerializeField] private AbilityDefinition _ability;
        [SerializeField] private DialogueDataSO _lockedDialogue;
        [SerializeField] private DialogueDataSO _unlockedDialogue;

        public override DialogueDataSO Select()
        {
            IAbilityQuery abilities = Managers.Instance.World;
            return abilities.IsUnlocked(_ability) ? _unlockedDialogue : _lockedDialogue;
        }
    }
}
