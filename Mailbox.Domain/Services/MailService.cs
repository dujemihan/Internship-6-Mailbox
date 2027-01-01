using Mailbox.Domain.Enums;
using Mailbox.Domain.Interfaces.Repositories;
using Mailbox.Domain.Interfaces.Services;
using Mailbox.Domain.Validation;

namespace Mailbox.Domain.Services
{
    internal sealed class MailService(
        IFolderRepository folderRepository,
        IUserRepository userRepository,
        IMessageRepository messageRepository) : IMailService
    {
        public IReadOnlyList<Records.Folder> GetFolders(string userEmail)
            => folderRepository.GetByUserEmail(userEmail);

        public IReadOnlyList<Records.Message> GetMessages(Guid folderId)
            => folderRepository.GetMessages(folderId);

        public ResponseResult CreateMessage(Guid fromGuid, Records.Message message)
        {
            Data.Entities.User? from = userRepository.GetByGuidWithFolders(fromGuid);

            if (from is null)
                return new ResponseResult(ResponseResultType.AuthError, "Sender does not exist.");

            var requestedEmails = message.ToEmails
                .Where(e => !string.IsNullOrWhiteSpace(e))
                .Select(e => e.Trim())
                .Distinct(StringComparer.OrdinalIgnoreCase)
                .ToList();

            if (requestedEmails.Count == 0)
                return new ResponseResult(ResponseResultType.ValidationError, "At least one recipient is required.");

            var invalidEmails = requestedEmails
                .Where(e => !Validator.IsEmailValid(e))
                .ToList();

            if (invalidEmails.Count > 0)
                return new ResponseResult(ResponseResultType.ValidationError, $"Invalid recipient address(es): {string.Join(", ", invalidEmails)}.");

            var to = userRepository.GetByAddressesWithFolders(requestedEmails);
            var foundEmails = to
                .Select(u => u.Email)
                .ToHashSet(StringComparer.OrdinalIgnoreCase);

            var missingEmails = requestedEmails
                .Where(e => !foundEmails.Contains(e))
                .ToList();

            if (missingEmails.Count > 0)
                return new ResponseResult(ResponseResultType.ValidationError, $"Recipient(s) do not exist: {string.Join(", ", missingEmails)}.");

            Data.Entities.Message CreateCopy(Data.Entities.User owner, bool isRead) => new()
            {
                Owner = owner,
                From = from,
                To = [.. to],
                Subject = message.Subject,
                Body = message.Body,
                Marked = false,
                IsRead = isRead
            };

            List<Data.Entities.Message> copies = [];

            var senderCopy = CreateCopy(from, isRead: true);
            from.Sent.Messages.Add(senderCopy);
            copies.Add(senderCopy);

            foreach (var recipient in to)
            {
                var recipientCopy = CreateCopy(recipient, isRead: false);
                recipient.Inbox.Messages.Add(recipientCopy);
                copies.Add(recipientCopy);
            }

            return new ResponseResult(messageRepository.AddRange(copies));
        }

        public ResponseResult MarkAsRead(Records.Message message)
        {
            var result = messageRepository.SetRead(message, isRead: true);

            return new ResponseResult(result);
        }
    }
}
