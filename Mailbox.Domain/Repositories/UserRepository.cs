using Mailbox.Data;
using Mailbox.Data.Entities;
using Mailbox.Domain.Interfaces.Repositories;

namespace Mailbox.Domain.Repositories
{
    internal class UserRepository(MailboxDbContext dbContext) : EntityRepository<User>(dbContext), IUserRepository
    {
        public User? GetByAddress(string address)
        {
            return DbContext.Users.SingleOrDefault(u => u.Email == address);
        }
    }
}
