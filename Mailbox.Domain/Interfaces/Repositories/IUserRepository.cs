using Mailbox.Data.Entities;

namespace Mailbox.Domain.Interfaces.Repositories
{
    internal interface IUserRepository : IEntityRepository<User>
    {
        User? GetByAddress(string address);
        User? GetByGuidWithFolders(Guid guid);
        IReadOnlyList<User> GetByAddressesWithFolders(IEnumerable<string> addresses);
    }
}
