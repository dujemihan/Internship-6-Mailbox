using Mailbox.Domain.Records;
using Mailbox.Domain.Validation;

namespace Mailbox.Domain.Interfaces.Services
{
    public interface IMailService
    {
        IReadOnlyList<Folder> GetFolders(string userEmail);
        IReadOnlyList<Message> GetMessages(Guid folderId);
        ResponseResult CreateMessage(Guid from, Message message);
        ResponseResult MarkAsRead(Message message);
    }
}

