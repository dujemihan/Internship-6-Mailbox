using Mailbox.Domain.Interfaces.Services;
using Mailbox.Domain.Records;
using Mailbox.Presentation.Actions;
using Mailbox.Presentation.Actions.Mail;
using Mailbox.Presentation.Interfaces;

namespace Mailbox.Presentation.Menus
{
    internal class NewMessageMenu(IMailService mailService, User user) : Menu
    {
        protected override string Title => "Nova poruka";
        internal readonly IList<User> To = [];
        internal string Subject { get; set; } = string.Empty;
        internal string Body { get; set; } = string.Empty;

        protected override Dictionary<string, IMenuAction> BuildOptions()
        {
            var options = new MenuOptions();

            return options
                .AddOption("4", new SendAction(mailService, user, this))
                .AddOption("5", new ExitAction(name: "Odustani"))
                .Build();
        }
    }
}
