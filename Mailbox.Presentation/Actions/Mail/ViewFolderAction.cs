using Mailbox.Domain.Interfaces.Services;
using Mailbox.Domain.Records;
using Mailbox.Presentation.Helpers;
using Mailbox.Presentation.Interfaces;
using Mailbox.Presentation.Menus;

namespace Mailbox.Presentation.Actions.Mail
{
    internal sealed class ViewFolderAction(IMailService mailService, Folder folder) : IMenuAction
    {
        public string Name => $"{folder.Name} ({(folder.UnreadCount > 0 ? $"{folder.MessageCount}, {folder.UnreadCount} nepročitana/e" : $"{folder.MessageCount}")})";

        public bool Execute()
        {
            var messages = folder.Messages.Value;

            if (messages.Count == 0)
            {
                Console.Clear();
                Console.WriteLine($"Mapa '{folder.Name}' je prazna.");
                Reader.PressAnyKey();
                return false;
            }

            new FolderMessagesMenu(mailService, folder, messages).Run();
            return false;
        }
    }
}

