using Mailbox.Data;
using Mailbox.Data.Entities;
using Mailbox.Domain.Enums;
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

        public ResponseResultType Add(T entity)
        {
            _dbSet.Add(entity);
            return SaveChanges();
        }

        public ResponseResultType AddRange(IEnumerable<T> entities)
        {
            _dbSet.AddRange(entities);
            return SaveChanges();
        }

        public ResponseResultType SaveChanges()
        {
            try
            {
                UpdateTimestamps();

                return DbContext.SaveChanges() > 0
                    ? ResponseResultType.Success
                    : ResponseResultType.NoChanges;
            }
            catch (DbUpdateException ex)
            {
                Console.Error.WriteLine($"{DateTime.UtcNow} Database error: {ex.InnerException?.Message ?? ex.Message}");
                return ResponseResultType.DatabaseError;
            }
        }

        private void UpdateTimestamps()
        {
            var changed = DbContext.ChangeTracker
                .Entries<Entity>()
                .Where(e => e.State == EntityState.Modified);

            foreach (var entry in changed)
                entry.Entity.UpdatedAt = DateTime.UtcNow;
        }
    }
}
