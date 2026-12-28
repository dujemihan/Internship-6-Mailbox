using Mailbox.Data.Entities;
using Mailbox.Domain.Interfaces.Services;
using Mailbox.Presentation.Actions;
using Mailbox.Presentation.Interfaces;

namespace Mailbox.Presentation.Menus
{
    internal class MainMenu(IAuthService authService) : Menu
    {
        private User User => authService.Current!;
        protected override string? Title => $"Glavni izbornik ({User.Email})";

        protected override Dictionary<string, IMenuAction> BuildOptions()
            => new MenuOptions()
            .AddOption("4", new ExitAction("Odjava"))
            .Build();
    }
}
