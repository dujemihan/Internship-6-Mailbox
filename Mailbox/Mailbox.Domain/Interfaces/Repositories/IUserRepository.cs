using Mailbox.Data.Entities;

namespace Mailbox.Domain.Interfaces.Repositories
{
    internal interface IUserRepository : IEntityRepository<User>
    {
        User? GetByAddress(string address);
    }
}
