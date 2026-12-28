namespace Mailbox.Domain.Interfaces.Services
{
    public interface IMailService
    {
        IReadOnlyList<Records.Folder> GetFolders(string userEmail);
        IReadOnlyList<Records.Message> GetMessages(Guid folderId);
    }
}

