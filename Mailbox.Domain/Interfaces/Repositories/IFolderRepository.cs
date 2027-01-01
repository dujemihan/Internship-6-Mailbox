using Mailbox.Data.Entities;

namespace Mailbox.Domain.Interfaces.Repositories
{
    internal interface IFolderRepository : IEntityRepository<Folder>
    {
        IReadOnlyList<Records.Folder> GetByUserEmail(string email);
        IReadOnlyList<Records.Message> GetMessages(Guid folderId);
        IReadOnlyList<Records.Message> GetFlaggedMessages(Guid userId);
    }
}

