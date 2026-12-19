namespace Mailbox.Data.Entities
{
    internal class Message : Entity
    {
        public required User From { get; init; }
        public ICollection<User> To { get; } = [];
        public string? Subject { get; }
        public string? Body { get; }
    }
}
