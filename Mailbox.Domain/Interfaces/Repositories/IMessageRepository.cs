using Mailbox.Data.Entities;
using Mailbox.Domain.Enums;

namespace Mailbox.Domain.Interfaces.Repositories
{
    internal interface IMessageRepository : IEntityRepository<Message>
    {
        public ResponseResultType SetRead(Domain.Records.Message message, bool isRead);
    }
}

