namespace Mailbox.Data.Entities
{
    public class User : Entity
    {
        public bool IsAdmin { get; init; } = false;
        public required string Name { get; set; }
        public required string Surname { get; set; }
        public required string Email { get; set; }
        public required string Password { get; set; }

        public Folder Inbox { get; } = new()
        {
            Name = "Inbox"
        };
        public Folder Sent { get; } = new()
        {
            Name = "Poslano"
        };
        public Folder Flagged { get; } = new()
        {
            Name = "Označene"
        };
        public Folder Trash { get; } = new()
        {
            Name = "Smeće"
        };
        public ICollection<Folder> UserFolders { get; } = [];
    }
}
