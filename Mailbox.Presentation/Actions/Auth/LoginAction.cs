using Mailbox.Domain.Interfaces.Services;
using Mailbox.Presentation.Helpers;
using Mailbox.Presentation.Interfaces;

namespace Mailbox.Presentation.Actions.Auth
{
    internal sealed class LoginAction(IAuthService authService) : IMenuAction
    {
        private readonly IAuthService _authService = authService;
        public string Name => "Prijava";

        public bool Execute()
        {
            Console.Clear();

            var email = Reader.ReadRequiredString("Unesite adresu e-pošte");
            var password = Reader.ReadRequiredStringHidden("Unesite lozinku");
            var result = _authService.Authenticate(email, password);

            if (!result.IsSuccess)
            {
                Writer.Error(result.Message!);
                Reader.PressAnyKey();
                return false;
            }

            Console.WriteLine("Uspješna prijava.");
            Reader.PressAnyKey();
            return false;
        }
    }
}
