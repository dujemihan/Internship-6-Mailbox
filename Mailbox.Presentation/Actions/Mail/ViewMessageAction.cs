using Mailbox.Domain.Interfaces.Services;
using Mailbox.Domain.Records;
using Mailbox.Presentation.Helpers;
using Mailbox.Presentation.Interfaces;

namespace Mailbox.Presentation.Actions.Mail
{
    internal sealed class ViewMessageAction(Message message, IMailService mailService, Action? onMarkedAsRead = null) : IMenuAction
    {
        public string Name
            => $"{(message.Marked ? "*" : " ")}{(message.IsRead ? " " : "•")} {message.CreatedAt.ToLocalTime():dd.MM.yyyy HH:mm} | {message.FromEmail} | {message.Subject ?? "(Bez predmeta)"}";

        public bool Execute()
        {
            if (!message.IsRead && mailService.MarkAsRead(message).IsSuccess)
                onMarkedAsRead?.Invoke();

            Console.Clear();
            Console.WriteLine($"Od:      {message.FromEmail}");
            Console.WriteLine($"Za:      {string.Join(", ", message.ToEmails)}");
            Console.WriteLine($"Predmet: {message.Subject ?? "(Bez predmeta)"}");
            Console.WriteLine($"Datum:   {message.CreatedAt.ToLocalTime():dd.MM.yyyy HH:mm}");
            Console.WriteLine(new string('-', 40));
            Console.WriteLine(message.Body ?? "");
            Console.WriteLine();
            Reader.PressAnyKey();
            return false;
        }
    }
}

