namespace Mailbox.Data.Entities
{
    internal class Folder : Entity
    {
        public required string Name { get; set; }
        public ICollection<Message> Messages { get; } = [];
    }
}
