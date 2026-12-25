using Mailbox.Data.Entities;

namespace Mailbox.Domain.Interfaces.Repositories
{
    internal interface IEntityRepository<T> where T : Entity
    {
        T? GetByGuid(Guid guid);
        IEnumerable<T> GetAll();
    }
}
