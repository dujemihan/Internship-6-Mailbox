using Mailbox.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;

namespace Mailbox.Domain.Factories
{
    public static class DbContext
    {
        private static DbContextOptions<MailboxDbContext> CreateDbContextOptions()
        {
            var config = new ConfigurationBuilder()
                .SetBasePath(AppContext.BaseDirectory)
                .AddJsonFile("appsettings.json", optional: false)
                .Build();

            var connString = config.GetConnectionString("Database");
            return new DbContextOptionsBuilder<MailboxDbContext>().UseNpgsql(connString).Options;
        }

        private static MailboxDbContext CreateDbContext()
            => new(CreateDbContextOptions());
    }
}
