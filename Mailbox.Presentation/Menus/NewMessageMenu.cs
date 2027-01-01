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
        internal readonly IList<string> To = [];
        internal string Subject { get; set; } = string.Empty;
        internal string Body { get; set; } = string.Empty;

        protected override Dictionary<string, IMenuAction> BuildOptions()
            => new MenuOptions()
                .AddOption("1", new EditToAction(this))
                .AddOption("2", new EditSubjectAction(this))
                .AddOption("4", new SendAction(mailService, user, this))
                .AddOption("5", new ExitAction(name: "Odustani"))
                .Build();
    }
}
