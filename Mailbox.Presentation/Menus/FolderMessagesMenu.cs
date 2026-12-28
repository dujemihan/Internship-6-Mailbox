using Mailbox.Domain.Records;
using Mailbox.Presentation.Actions;
using Mailbox.Presentation.Actions.Mail;
using Mailbox.Presentation.Interfaces;

namespace Mailbox.Presentation.Menus
{
    internal sealed class FolderMessagesMenu(Folder folder, IReadOnlyList<Message> messages) : Menu
    {
        protected override string? Title => folder.Name;

        protected override Dictionary<string, IMenuAction> BuildOptions()
        {
            var options = new MenuOptions();

            for (int i = 0; i < messages.Count; i++)
                options.AddOption((i + 1).ToString(), new ViewMessageAction(messages[i]));

            return options
                .AddOption("0", new ExitAction("Natrag"))
                .Build();
        }
    }
}

