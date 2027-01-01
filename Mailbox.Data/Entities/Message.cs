namespace Mailbox.Data.Entities
{
    public class Message : Entity
    {
        public required User Owner { get; init; }
        public required User From { get; init; }
        public ICollection<User> To { get; init; } = [];
        public string? Subject { get; init; }
        public string? Body { get; init; }
        public bool Marked { get; set; } = false;
        public bool IsRead { get; set; } = false;
    }
}
