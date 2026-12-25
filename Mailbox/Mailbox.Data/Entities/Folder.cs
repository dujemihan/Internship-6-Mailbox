namespace Mailbox.Data.Entities
{
    public class Folder : Entity
    {
        public required string Name { get; set; }
        public ICollection<Message> Messages { get; } = [];
    }
}
