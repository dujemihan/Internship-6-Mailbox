using Mailbox.Data;
using Mailbox.Data.Entities;
using Mailbox.Domain.Interfaces.Repositories;

namespace Mailbox.Domain.Repositories
{
    internal class MessageRepository(MailboxDbContext dbContext) : EntityRepository<Message>(dbContext), IMessageRepository
    {
    }
}

