using Mailbox.Domain.Factories;
using Mailbox.Domain.Interfaces.Services;
using Mailbox.Presentation.Helpers;
using Mailbox.Presentation.Interfaces;
using Mailbox.Presentation.Menus;

namespace Mailbox.Presentation.Actions.Auth
{
    internal sealed class LoginAction(IAuthService authService) : IMenuAction
    {
        public string Name => "Prijava";

        public bool Execute()
        {
            Console.Clear();

            var email = Reader.ReadString("Unesite adresu e-pošte", required: true);
            var password = Reader.ReadString("Unesite lozinku", required: true, hidden: true);
            var result = authService.Authenticate(email, password);

            if (!result.IsSuccess)
            {
                Writer.Error($"Greška pri prijavi: {result.Message!}");
                Reader.PressAnyKey();
                return false;
            }

            new MainMenu(authService, DbContext.CreateMailService()).Run();
            return false;
        }
    }
}
