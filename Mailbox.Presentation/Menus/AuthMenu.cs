using Mailbox.Domain.Interfaces.Services;
using Mailbox.Presentation.Actions;
using Mailbox.Presentation.Actions.Auth;
using Mailbox.Presentation.Interfaces;

namespace Mailbox.Presentation.Menus
{
    internal sealed class AuthMenu(IAuthService authService) : Menu
    {
        protected override string? Title => "Autentikacija";

        protected override Dictionary<string, IMenuAction> BuildOptions()
        {
            return new MenuOptions()
                .AddOption("1", new LoginAction(authService))
                .AddOption("2", new RegisterAction(authService))
                .AddOption("3", new ExitAction())
                .Build();
        }
    }
}
