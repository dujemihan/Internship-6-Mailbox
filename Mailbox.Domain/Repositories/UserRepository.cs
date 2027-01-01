using Mailbox.Data;
using Mailbox.Data.Entities;
using Mailbox.Domain.Interfaces.Repositories;
using Microsoft.EntityFrameworkCore;

namespace Mailbox.Domain.Repositories
{
    internal class UserRepository(MailboxDbContext dbContext) : EntityRepository<User>(dbContext), IUserRepository
    {
        public User? GetByAddress(string address)
        {
            return DbContext.Users.SingleOrDefault(u => u.Email == address);
        }

        public User? GetByGuidWithFolders(Guid guid)
        {
            return DbContext.Users
                .Include(u => u.Inbox)
                .Include(u => u.Sent)
                .SingleOrDefault(u => u.Id == guid);
        }

        public IReadOnlyList<User> GetByAddressesWithFolders(IEnumerable<string> addresses)
        {
            var normalized = addresses
                .Select(a => a.Trim().ToLowerInvariant())
                .Distinct()
                .ToList();

            if (normalized.Count == 0)
                return [];

            return DbContext.Users
                .Include(u => u.Inbox)
                .Include(u => u.Sent)
                .Where(u => normalized.Contains(u.Email.ToLower()))
                .ToList();
        }
    }
}
