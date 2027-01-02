namespace ProjectRE
{
    using UnityEngine;

    [RequireComponent(typeof(Collider2D))]
    public class NPCDialogue : MonoBehaviour, IInteractable
    {
        [SerializeField] private DialogueSelector _selector;

        private readonly DialogueSequencePlayer _sequencePlayer = new();

        private void OnEnable()
        {
            _sequencePlayer.RegisterDialogue(Managers.Instance.UI.InGameUI.Dialogue);
        }
    
        private void OnDisable()
        {
            _sequencePlayer.UnregisterDialogue();
        }

        public string ActionName => "대화하기";

        public void Interact()
        {
            _sequencePlayer.Play(_selector.Select());
        }
    }
}
