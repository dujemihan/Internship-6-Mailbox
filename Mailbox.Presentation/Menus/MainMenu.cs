using Mailbox.Domain.Interfaces.Services;
using Mailbox.Presentation.Actions;
using Mailbox.Presentation.Interfaces;

namespace Mailbox.Presentation.Menus
{
    internal class MainMenu(IAuthService authService) : Menu
    {
        protected override string? Title => $"Glavni izbornik ({authService.Current.Email})";

        protected override Dictionary<string, IMenuAction> BuildOptions()
            => new MenuOptions()
            .AddOption("4", new ExitAction("Odjava"))
            .Build();
    }
}
