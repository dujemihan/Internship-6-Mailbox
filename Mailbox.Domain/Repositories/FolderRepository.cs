using Mailbox.Data;
using Mailbox.Data.Entities;
using Mailbox.Domain.Interfaces.Repositories;
using Microsoft.EntityFrameworkCore;

namespace Mailbox.Domain.Repositories
{
    internal class FolderRepository(MailboxDbContext dbContext) : EntityRepository<Folder>(dbContext), IFolderRepository
    {
        public IReadOnlyList<Records.Folder> GetByUserEmail(string email)
        {
            var result = DbContext.Users
                .AsNoTracking()
                .Where(u => u.Email == email)
                .Select(u => new
                {
                    Inbox = new { u.Inbox.Id, u.Inbox.Name, Count = u.Inbox.Messages.Count },
                    Sent = new { u.Sent.Id, u.Sent.Name, Count = u.Sent.Messages.Count },
                    Flagged = new { u.Flagged.Id, u.Flagged.Name, Count = u.Flagged.Messages.Count },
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
                CreateFolder(result.Flagged.Id, result.Flagged.Name, result.Flagged.Count),
                CreateFolder(result.Trash.Id, result.Trash.Name, result.Trash.Count),
                .. result.UserFolders.Select(f => CreateFolder(f.Id, f.Name, f.Count))
            ];
        }

        private Records.Folder CreateFolder(Guid id, string name, int count)
            => new(id, name, count, new(() => GetMessages(id)));

        public IReadOnlyList<Records.Message> GetMessages(Guid folderId)
        {
            return DbContext.Folders
                .AsNoTracking()
                .Where(f => f.Id == folderId)
                .SelectMany(f => f.Messages)
                .OrderByDescending(m => m.CreatedAt)
                .Select(m => new
                {
                    m.Id,
                    FromEmail = m.From.Email,
                    ToEmails = m.To.Select(t => t.Email).ToList(),
                    m.Subject,
                    m.Body,
                    m.Marked,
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
                    m.CreatedAt))
                .ToList();
        }
    }
}

