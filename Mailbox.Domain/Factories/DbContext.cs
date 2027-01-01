using Mailbox.Data;
using Mailbox.Data.Seed;
using Mailbox.Domain.Interfaces.Services;
using Mailbox.Domain.Repositories;
using Mailbox.Domain.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;

namespace Mailbox.Domain.Factories
{
    public static class DbContext
    {
        private static readonly Lazy<DbContextOptions<MailboxDbContext>> _dbContextOptions = new(CreateDbContextOptions);

        private static DbContextOptions<MailboxDbContext> CreateDbContextOptions()
        {
            var config = new ConfigurationBuilder()
                .SetBasePath(AppContext.BaseDirectory)
                .AddJsonFile("appsettings.json", optional: false)
                .Build();

            var connectionString = config.GetConnectionString("Database");
            if (string.IsNullOrWhiteSpace(connectionString))
                throw new InvalidOperationException("Connection string 'Database' is missing or empty in appsettings.json.");

            return new DbContextOptionsBuilder<MailboxDbContext>()
                .UseNpgsql(connectionString)
                .UseSeeding((context, _) => DatabaseSeeder.Seed((MailboxDbContext)context))
                .UseAsyncSeeding((context, _, cancellationToken) => DatabaseSeeder.SeedAsync((MailboxDbContext)context, cancellationToken))
                .Options;
        }

        private static MailboxDbContext CreateDbContext()
            => new(_dbContextOptions.Value);

        public static IAuthService CreateAuthService()
            => new AuthService(new UserRepository(CreateDbContext()));

        public static IMailService CreateMailService()
        {
            var dbContext = CreateDbContext();
            return new MailService(
                new FolderRepository(dbContext),
                new UserRepository(dbContext),
                new MessageRepository(dbContext));
        }
    }
}
