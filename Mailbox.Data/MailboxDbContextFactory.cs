using Mailbox.Data.Seed;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Microsoft.Extensions.Configuration;

namespace Mailbox.Data
{
    internal class MailboxDbContextFactory : IDesignTimeDbContextFactory<MailboxDbContext>
    {
        public MailboxDbContext CreateDbContext(string[] args)
        {
            var configuration = new ConfigurationBuilder()
                .SetBasePath(AppContext.BaseDirectory)
                .AddJsonFile("appsettings.json", optional: false)
                .Build();

            var connectionString = configuration.GetConnectionString("Database")
                ?? throw new InvalidOperationException("Connection string 'Database' not found in appsettings.json.");

            var options = new DbContextOptionsBuilder<MailboxDbContext>()
                .UseNpgsql(connectionString)
                .UseSeeding((context, _) => DatabaseSeeder.Seed((MailboxDbContext)context))
                .UseAsyncSeeding((context, _, cancellationToken) => DatabaseSeeder.SeedAsync((MailboxDbContext)context, cancellationToken))
                .Options;

            return new MailboxDbContext(options);
        }
    }
}

