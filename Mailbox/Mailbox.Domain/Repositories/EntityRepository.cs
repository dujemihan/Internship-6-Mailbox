using Mailbox.Data;
using Mailbox.Data.Entities;
using Mailbox.Domain.Interfaces.Repositories;
using Microsoft.EntityFrameworkCore;

namespace Mailbox.Domain.Repositories
{
    internal abstract class EntityRepository<T> : IEntityRepository<T> where T : Entity
    {
        protected readonly MailboxDbContext DbContext;
        private readonly DbSet<T> _dbSet;

        internal EntityRepository(MailboxDbContext dbContext)
        {
            DbContext = dbContext;
            _dbSet = dbContext.Set<T>();
        }

        public T? GetByGuid(Guid guid) => _dbSet.Find(guid);
        public IEnumerable<T> GetAll() => _dbSet.ToList();
    }
}
