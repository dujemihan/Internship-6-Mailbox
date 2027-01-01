using Mailbox.Presentation.Helpers;
using Mailbox.Presentation.Interfaces;
using Mailbox.Presentation.Menus;

namespace Mailbox.Presentation.Actions.Mail
{
    internal class EditSubjectAction(NewMessageMenu message) : IMenuAction
    {
        public string Name => $"Predmet: {(string.IsNullOrWhiteSpace(message.Subject) ? "(prazno)" : message.Subject)}";

        public bool Execute()
        {
            Console.Clear();
            message.Subject = Reader.ReadString("Unesite novi predmet (prazno - nema promjene)", fallback: message.Subject);
            return false;
        }
    }
}
