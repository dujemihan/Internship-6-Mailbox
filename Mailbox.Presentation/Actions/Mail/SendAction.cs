using Mailbox.Domain.Interfaces.Services;
using Mailbox.Domain.Records;
using Mailbox.Presentation.Helpers;
using Mailbox.Presentation.Interfaces;
using Mailbox.Presentation.Menus;

namespace Mailbox.Presentation.Actions.Mail
{
    internal class SendAction(IMailService mailService, User from, NewMessageMenu message) : IMenuAction
    {
        public string Name => "Pošalji";

        public bool Execute()
        {
            var msgRecord = new Message(Guid.Empty, from.Email,
                message.To.Select(u => u.Email).ToList(), message.Subject, message.Body, false, DateTime.UtcNow);
            var result = mailService.CreateMessage(from.Id, msgRecord);

            if (!result.IsSuccess)
                Writer.Error($"Došlo je do greške pri slanju: {result.Message}");
            else
                Console.WriteLine("Poruka uspješno poslana.");

            Reader.PressAnyKey();
            return result.IsSuccess;
        }
    }
}
