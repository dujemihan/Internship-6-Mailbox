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
            SeedUsers(dbContext);
            SeedMessages(dbContext);
        }

        public static async Task SeedAsync(MailboxDbContext dbContext, CancellationToken cancellationToken = default)
        {
            await SeedUsersAsync(dbContext, cancellationToken);
            await SeedMessagesAsync(dbContext, cancellationToken);
        }

        private static void SeedUsers(MailboxDbContext dbContext)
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

        private static async Task SeedUsersAsync(MailboxDbContext dbContext, CancellationToken cancellationToken)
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

        private static void SeedMessages(MailboxDbContext dbContext)
        {
            if (dbContext.Messages.Any())
                return;

            var users = dbContext.Users
                .Include(u => u.Inbox)
                .Include(u => u.Sent)
                .Include(u => u.Trash)
                .ToDictionary(u => u.Email, StringComparer.OrdinalIgnoreCase);

            var messages = BuildSeedMessages(users);
            if (messages.Count == 0)
                return;

            dbContext.Messages.AddRange(messages);
            dbContext.SaveChanges();
        }

        private static async Task SeedMessagesAsync(MailboxDbContext dbContext, CancellationToken cancellationToken)
        {
            if (await dbContext.Messages.AnyAsync(cancellationToken))
                return;

            var users = (await dbContext.Users
                    .Include(u => u.Inbox)
                    .Include(u => u.Sent)
                    .Include(u => u.Trash)
                    .ToListAsync(cancellationToken))
                .ToDictionary(u => u.Email, StringComparer.OrdinalIgnoreCase);

            var messages = BuildSeedMessages(users);
            if (messages.Count == 0)
                return;

            dbContext.Messages.AddRange(messages);
            await dbContext.SaveChangesAsync(cancellationToken);
        }

        private static List<Message> BuildSeedMessages(Dictionary<string, User> users)
        {
            if (!users.TryGetValue("admin@mailbox.hr", out var admin) ||
                !users.TryGetValue("ana.kovac@mailbox.hr", out var ana) ||
                !users.TryGetValue("marko.horvat@mailbox.hr", out var marko) ||
                !users.TryGetValue("ivan.babic@mailbox.hr", out var ivan))
            {
                return [];
            }

            List<Message> messages = [];

            void Create(
                User from,
                User[] to,
                string subject,
                string body,
                DateTime createdAt,
                params (User Owner, bool IsRead, bool Marked, Folder[] Folders)[] copies)
            {
                foreach (var copy in copies)
                {
                    var message = new Message
                    {
                        Owner = copy.Owner,
                        From = from,
                        Subject = subject,
                        Body = body,
                        IsRead = copy.IsRead,
                        Marked = copy.Marked,
                        CreatedAt = createdAt,
                        UpdatedAt = createdAt
                    };

                    foreach (var recipient in to)
                        message.To.Add(recipient);

                    foreach (var folder in copy.Folders)
                        folder.Messages.Add(message);

                    messages.Add(message);
                }
            }

            static DateTime Utc(int day, int hour, int minute)
                => new(2025, 1, day, hour, minute, 0, DateTimeKind.Utc);

            // Announcements & direct emails
            Create(
                admin, [ana, marko, ivan],
                "Dobrodošli u Mailbox",
                "Pozdrav svima,\n\nVaši računi su aktivni i možete početi slati poruke.",
                Utc(2, 8, 0),
                (admin, true, false, [admin.Sent]),
                (ana, true, true, [ana.Inbox]),
                (marko, true, false, [marko.Inbox]),
                (ivan, false, true, [ivan.Inbox]));

            Create(
                admin, [ana, marko, ivan],
                "Pravila korištenja sustava",
                "Podsjetnik da čuvate svoje lozinke sigurnima i redovito čistite mapu Smeće.",
                Utc(2, 12, 30),
                (admin, true, true, [admin.Sent]),
                (ana, true, false, [ana.Inbox]),
                (marko, false, false, [marko.Inbox]),
                (ivan, true, false, [ivan.Inbox]));

            // 6-message conversation thread
            Create(
                ana, [marko, ivan],
                "Plan za prezentaciju projekta",
                "Hej dečki,\n\nPredlažem da podijelimo slajdove za prezentaciju u petak. Tko može preuzeti uvod i arhitekturu?",
                Utc(3, 9, 0),
                (ana, true, false, [ana.Sent]),
                (marko, true, true, [marko.Inbox]),
                (ivan, true, false, [ivan.Inbox]));

            Create(
                marko, [ana, ivan],
                "Re: Plan za prezentaciju projekta",
                "Bok Ana,\n\nJa mogu složiti arhitekturu i dijagram baze podataka do četvrtka ujutro.",
                Utc(3, 10, 15),
                (marko, true, false, [marko.Sent]),
                (ana, true, false, [ana.Inbox]),
                (ivan, true, false, [ivan.Inbox]));

            Create(
                ivan, [ana, marko],
                "Re: Plan za prezentaciju projekta",
                "Super, onda ja preuzimam demo uživo i testne podatke. Javim kad seed bude spreman.",
                Utc(3, 11, 40),
                (ivan, true, false, [ivan.Sent]),
                (ana, true, false, [ana.Inbox]),
                (marko, true, false, [marko.Inbox]));

            Create(
                ana, [marko],
                "Re: Plan za prezentaciju projekta",
                "Hvala Marko! Možeš li mi poslati dijagram kad bude gotov da ga uskladim s uvodom?",
                Utc(3, 14, 20),
                (ana, true, true, [ana.Sent]),
                (marko, false, false, [marko.Inbox]));

            Create(
                marko, [ana],
                "Re: Plan za prezentaciju projekta",
                "Naravno, šaljem ti čim završim ER shemu večeras.",
                Utc(3, 16, 5),
                (marko, true, false, [marko.Sent]),
                (ana, false, false, [ana.Inbox]));

            Create(
                ana, [marko, ivan, admin],
                "Re: Plan za prezentaciju projekta",
                "Pozdrav svima,\n\nSvi dijelovi su spojeni i spremni za prezentaciju. Vidimo se sutra u 10:00!",
                Utc(4, 8, 30),
                (ana, true, false, [ana.Sent]),
                (marko, false, false, [marko.Inbox]),
                (ivan, false, false, [ivan.Inbox]),
                (admin, true, true, [admin.Inbox]));

            // Follow-ups & single-recipient messages
            Create(
                admin, [ivan],
                "Pristup repozitoriju",
                "Bok Ivane,\n\nDodan ti je pristup repozitoriju. Javi ako nešto ne radi.",
                Utc(4, 11, 0),
                (admin, true, false, [admin.Sent]),
                (ivan, true, true, [ivan.Inbox]));

            Create(
                ivan, [admin],
                "Pitanje oko migracije baze",
                "Pozdrav,\n\nTrebam li pokrenuti novu migraciju nakon promjene seed podataka?",
                Utc(4, 15, 0),
                (ivan, true, false, [ivan.Sent]),
                (admin, false, true, [admin.Inbox]));

            Create(
                marko, [admin],
                "Prijedlog za backup",
                "Bok,\n\nPredlažem da automatiziramo dnevni backup baze jednom tjedno.",
                Utc(5, 9, 0),
                (marko, true, false, [marko.Sent]),
                (admin, false, true, [admin.Inbox]));

            Create(
                admin, [ana, marko],
                "Pregled tjednog statusa",
                "Možete li ukratko napisati što je gotovo ovaj tjedan prije sastanka?",
                Utc(5, 13, 15),
                (admin, true, false, [admin.Sent]),
                (ana, false, true, [ana.Inbox]),
                (marko, false, false, [marko.Inbox]));

            // Trash messages across all users
            Create(
                marko, [ana, ivan, admin],
                "Testna poruka - zanemariti",
                "Samo provjeravam radi li slanje na više primatelja.",
                Utc(5, 18, 0),
                (marko, true, false, [marko.Sent, marko.Trash]),
                (ana, true, false, [ana.Trash]),
                (ivan, true, false, [ivan.Trash]),
                (admin, true, false, [admin.Trash]));

            Create(
                ivan, [ana],
                "Stari link za dokumentaciju",
                "Ovo je stari link koji više ne vrijedi, pošaljem novi kasnije.",
                Utc(6, 8, 15),
                (ivan, true, false, [ivan.Trash]),
                (ana, true, false, [ana.Trash]));

            Create(
                ana, [marko],
                "Pogrešan privitak",
                "Ignoriraj ovu poruku, poslala sam krivu verziju tablice.",
                Utc(6, 10, 0),
                (ana, true, false, [ana.Sent]),
                (marko, false, false, [marko.Trash]));

            Create(
                admin, [ana, marko, ivan],
                "Podsjetnik: ažuriranje poslužitelja (otkazano)",
                "Planirano održavanje za večeras je otkazano.",
                Utc(6, 11, 30),
                (admin, true, false, [admin.Trash]),
                (ana, true, false, [ana.Trash]),
                (marko, true, false, [marko.Trash]),
                (ivan, false, false, [ivan.Trash]));

            Create(
                ivan, [admin],
                "Duplikat prijave greške",
                "Ova prijava je duplikat prethodne poruke, slobodno obriši.",
                Utc(6, 12, 45),
                (ivan, true, false, [ivan.Sent]),
                (admin, false, false, [admin.Trash]));

            return messages;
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
                Folder[] folders = [user.Inbox, user.Sent, user.Trash];
                foreach (var folder in folders)
                {
                    folder.UpdatedAt = SeedTimestamp;
                    dbContext.Entry(folder).Property(f => f.CreatedAt).CurrentValue = SeedTimestamp;
                }
            }
        }
    }
}

