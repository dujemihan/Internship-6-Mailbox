using Mailbox.Data;
using Mailbox.Data.Entities;
using Mailbox.Domain.Interfaces.Repositories;
using Microsoft.EntityFrameworkCore;

namespace Mailbox.Domain.Repositories
{
    internal class FolderRepository(MailboxDbContext dbContext) : EntityRepository<Folder>(dbContext), IFolderRepository
    {
        private const string FlaggedFolderName = "Označene";

        public IReadOnlyList<Records.Folder> GetByUserEmail(string email)
        {
            var result = DbContext.Users
                .AsNoTracking()
                .Where(u => u.Email == email)
                .Select(u => new
                {
                    u.Id,
                    Inbox = new { u.Inbox.Id, u.Inbox.Name, Count = u.Inbox.Messages.Count },
                    Sent = new { u.Sent.Id, u.Sent.Name, Count = u.Sent.Messages.Count },
                    FlaggedCount = DbContext.Messages.Count(m =>
                        m.Owner.Id == u.Id &&
                        m.Marked &&
                        !u.Trash.Messages.Any(tm => tm.Id == m.Id)),
                    Trash = new { u.Trash.Id, u.Trash.Name, Count = u.Trash.Messages.Count },
                    UserFolders = u.UserFolders
                        .OrderBy(f => f.Name)
                        .Select(f => new { f.Id, f.Name, Count = f.Messages.Count })
                        .ToList()
                })
                .SingleOrDefault();

            if (result is null)
                return [];

            return
            [
                CreateFolder(result.Inbox.Id, result.Inbox.Name, result.Inbox.Count),
                CreateFolder(result.Sent.Id, result.Sent.Name, result.Sent.Count),
                new Records.Folder(
                    Guid.Empty,
                    FlaggedFolderName,
                    result.FlaggedCount,
                    new(() => GetFlaggedMessages(result.Id))),
                CreateFolder(result.Trash.Id, result.Trash.Name, result.Trash.Count),
                .. result.UserFolders.Select(f => CreateFolder(f.Id, f.Name, f.Count))
            ];
        }

        private Records.Folder CreateFolder(Guid id, string name, int count)
            => new(id, name, count, new(() => GetMessages(id)));

        public IReadOnlyList<Records.Message> GetMessages(Guid folderId)
            => ProjectMessages(
                DbContext.Folders
                    .AsNoTracking()
                    .Where(f => f.Id == folderId)
                    .SelectMany(f => f.Messages));

        public IReadOnlyList<Records.Message> GetFlaggedMessages(Guid userId)
            => ProjectMessages(
                DbContext.Messages
                    .AsNoTracking()
                    .Where(m =>
                        m.Owner.Id == userId &&
                        m.Marked &&
                        !DbContext.Users
                            .Where(u => u.Id == userId)
                            .SelectMany(u => u.Trash.Messages)
                            .Any(tm => tm.Id == m.Id)));

        private static IReadOnlyList<Records.Message> ProjectMessages(IQueryable<Message> query)
            => query
                .OrderByDescending(m => m.CreatedAt)
                .Select(m => new
                {
                    m.Id,
                    FromEmail = m.From.Email,
                    ToEmails = m.To.Select(t => t.Email).ToList(),
                    m.Subject,
                    m.Body,
                    m.Marked,
                    m.IsRead,
                    m.CreatedAt
                })
                .AsEnumerable()
                .Select(m => new Records.Message(
                    m.Id,
                    m.FromEmail,
                    m.ToEmails,
                    m.Subject,
                    m.Body,
                    m.Marked,
                    m.IsRead,
                    m.CreatedAt))
                .ToList();
    }
}

