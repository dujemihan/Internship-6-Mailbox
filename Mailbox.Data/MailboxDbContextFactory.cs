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
                .Options;

            return new MailboxDbContext(options);
        }
    }
}

