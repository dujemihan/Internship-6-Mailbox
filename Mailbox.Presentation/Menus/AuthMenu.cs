using Mailbox.Domain.Interfaces.Services;
using Mailbox.Presentation.Actions;
using Mailbox.Presentation.Actions.Auth;
using Mailbox.Presentation.Interfaces;

namespace Mailbox.Presentation.Menus
{
    internal sealed class AuthMenu(IAuthService authService) : Menu
    {
        protected override string? Title => "Autentikacija";
        private readonly IAuthService _authService = authService;

        protected override Dictionary<string, IMenuAction> BuildOptions()
        {
            return new MenuOptions()
                .AddOption("1", new LoginAction(_authService))
                .AddOption("2", new RegisterAction(_authService))
                .AddOption("3", new ExitAction())
                .Build();
        }
    }
}
