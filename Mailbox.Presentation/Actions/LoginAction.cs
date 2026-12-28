using Mailbox.Domain.Interfaces.Services;
using Mailbox.Presentation.Interfaces;

namespace Mailbox.Presentation.Actions
{
    internal sealed class LoginAction(IAuthService authService) : IMenuAction
    {
        private readonly IAuthService _authService = authService;
        public string Name => "Prijava";

        public bool Execute()
        {
            return false;
        }
    }
}
