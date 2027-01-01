using Mailbox.Domain.Interfaces.Services;
using Mailbox.Presentation.Actions;
using Mailbox.Presentation.Actions.Mail;
using Mailbox.Presentation.Interfaces;

namespace Mailbox.Presentation.Menus
{
    internal class MainMenu(IAuthService authService, IMailService mailService) : Menu
    {
        protected override string? Title => $"Glavni izbornik ({authService.Current.Email})";

        protected override Dictionary<string, IMenuAction> BuildOptions()
            => new MenuOptions()
            .AddOption("1", new SelectFolderAction(authService, mailService))
            .AddOption("2", new CreateMailAction(authService, mailService))
            .AddOption("4", new ExitAction("Odjava"))
            .Build();
    }
}
