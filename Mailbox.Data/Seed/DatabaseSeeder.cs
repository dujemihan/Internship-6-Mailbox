using Mailbox.Data.Entities;
using Microsoft.EntityFrameworkCore;
using BCryptHash = BCrypt.Net.BCrypt;

namespace Mailbox.Data.Seed
{
    public static class DatabaseSeeder
    {
        private static readonly DateTime SeedTimestamp = new(2025, 1, 1, 0, 0, 0, DateTimeKind.Utc);

        private sealed record SeedUser(string Name, string Surname, string Email, string Password, bool IsAdmin = false);

        // Local development/demo credentials only.
        private static readonly SeedUser[] DefaultUsers =
        [
            new("Admin", "User", "admin@mailbox.hr", "Admin123!", IsAdmin: true),
            new("Ana", "Kovač", "ana.kovac@mailbox.hr", "Ana123!"),
            new("Marko", "Horvat", "marko.horvat@mailbox.hr", "Marko123!"),
            new("Ivan", "Babić", "ivan.babic@mailbox.hr", "Ivan123!")
        ];

        public static void Seed(MailboxDbContext dbContext)
        {
            var existingEmails = dbContext.Users
                .Select(u => u.Email)
                .ToHashSet(StringComparer.OrdinalIgnoreCase);

            var usersToAdd = BuildMissingUsers(existingEmails);
            if (usersToAdd.Count == 0)
                return;

            dbContext.Users.AddRange(usersToAdd);
            ApplyFolderTimestamps(dbContext, usersToAdd);
            dbContext.SaveChanges();
        }

        public static async Task SeedAsync(MailboxDbContext dbContext, CancellationToken cancellationToken = default)
        {
            var existingEmails = (await dbContext.Users
                    .Select(u => u.Email)
                    .ToListAsync(cancellationToken))
                .ToHashSet(StringComparer.OrdinalIgnoreCase);

            var usersToAdd = BuildMissingUsers(existingEmails);
            if (usersToAdd.Count == 0)
                return;

            dbContext.Users.AddRange(usersToAdd);
            ApplyFolderTimestamps(dbContext, usersToAdd);
            await dbContext.SaveChangesAsync(cancellationToken);
        }

        private static List<User> BuildMissingUsers(HashSet<string> existingEmails)
            => DefaultUsers
                .Where(u => !existingEmails.Contains(u.Email))
                .Select(u => new User
                {
                    Name = u.Name,
                    Surname = u.Surname,
                    Email = u.Email,
                    Password = BCryptHash.HashPassword(u.Password),
                    IsAdmin = u.IsAdmin,
                    CreatedAt = SeedTimestamp,
                    UpdatedAt = SeedTimestamp
                })
                .ToList();

        private static void ApplyFolderTimestamps(MailboxDbContext dbContext, List<User> users)
        {
            foreach (var user in users)
            {
                Folder[] folders = [user.Inbox, user.Sent, user.Flagged, user.Trash];
                foreach (var folder in folders)
                {
                    folder.UpdatedAt = SeedTimestamp;
                    dbContext.Entry(folder).Property(f => f.CreatedAt).CurrentValue = SeedTimestamp;
                }
            }
        }
    }
}

