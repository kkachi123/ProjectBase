namespace ProjectRE
{
    public interface IInteractable
    {
        /// <summary>상호작용하면 하는 일. 대상 위에 조작과 함께 띄운다.</summary>
        string ActionName { get; }

        void Interact();
    }
}
