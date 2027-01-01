using Mailbox.Data.Entities;
using Mailbox.Domain.Enums;

namespace Mailbox.Domain.Interfaces.Repositories
{
    internal interface IEntityRepository<T> where T : Entity
    {
        T? GetByGuid(Guid guid);
        IEnumerable<T> GetAll();
        ResponseResultType Add(T entity);
        ResponseResultType AddRange(IEnumerable<T> entities);
    }
}
