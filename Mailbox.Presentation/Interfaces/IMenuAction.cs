namespace Mailbox.Presentation.Interfaces
{
    internal interface IMenuAction
    {
        public string? Name { get; }
        public bool Execute();
    }
}
