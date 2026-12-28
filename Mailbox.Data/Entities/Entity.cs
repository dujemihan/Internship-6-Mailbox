namespace Mailbox.Data.Entities
{
    public abstract class Entity
    {
        public Guid Id { get; } = Guid.NewGuid();
        public DateTime CreatedAt { get; init; } = DateTime.UtcNow;
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
    }
}
