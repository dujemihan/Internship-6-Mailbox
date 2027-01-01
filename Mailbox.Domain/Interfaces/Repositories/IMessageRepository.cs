using Mailbox.Data.Entities;

namespace Mailbox.Domain.Interfaces.Repositories
{
    internal interface IMessageRepository : IEntityRepository<Message>
    {
    }
}

