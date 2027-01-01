using Mailbox.Data;
using Mailbox.Data.Entities;
using Mailbox.Domain.Enums;
using Mailbox.Domain.Interfaces.Repositories;

namespace Mailbox.Domain.Repositories
{
    internal class MessageRepository(MailboxDbContext dbContext) : EntityRepository<Message>(dbContext), IMessageRepository
    {
        public ResponseResultType SetRead(Domain.Records.Message message, bool isRead)
        {
            var entity = GetByGuid(message.Id);
            if (entity is null)
                return ResponseResultType.NotFound;

            entity.IsRead = isRead;
            return SaveChanges();
        }
    }
}

