using Mailbox.Domain.Interfaces.Repositories;
using Mailbox.Domain.Interfaces.Services;

namespace Mailbox.Domain.Services
{
    internal sealed class MailService(IFolderRepository folderRepository) : IMailService
    {
        public IReadOnlyList<Records.Folder> GetFolders(string userEmail)
            => folderRepository.GetByUserEmail(userEmail);

        public IReadOnlyList<Records.Message> GetMessages(Guid folderId)
            => folderRepository.GetMessages(folderId);
    }
}

