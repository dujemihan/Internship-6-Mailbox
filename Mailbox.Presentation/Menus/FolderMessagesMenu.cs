using Mailbox.Domain.Interfaces.Services;
using Mailbox.Domain.Records;
using Mailbox.Presentation.Actions;
using Mailbox.Presentation.Actions.Mail;
using Mailbox.Presentation.Interfaces;

namespace Mailbox.Presentation.Menus
{
    internal sealed class FolderMessagesMenu(IMailService mailService, Folder folder,
        IReadOnlyList<Message> messages) : Menu
    {
        private readonly List<Message> _messages = [.. messages];

        protected override string? Title => folder.Name;

        protected override Dictionary<string, IMenuAction> BuildOptions()
        {
            var options = new MenuOptions();

            for (int i = 0; i < _messages.Count; i++)
            {
                var index = i;
                options.AddOption(
                    (i + 1).ToString(),
                    new ViewMessageAction(
                        _messages[index],
                        mailService,
                        () => _messages[index] = _messages[index] with { IsRead = true }));
            }

            return options
                .AddOption("0", new ExitAction("Natrag"))
                .Build();
        }
    }
}

