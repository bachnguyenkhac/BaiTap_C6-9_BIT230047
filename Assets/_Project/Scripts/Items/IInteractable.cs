namespace DungeonAdventure.Items
{
    /// <summary>Vật thể trong màn mà nhân vật có thể bấm nút để tương tác.</summary>
    public interface IInteractable
    {
        string Prompt { get; }
        bool CanInteract { get; }
        void Interact();
    }
}
