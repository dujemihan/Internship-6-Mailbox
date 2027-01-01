using Mailbox.Domain.Interfaces.Services;
using Mailbox.Presentation.Interfaces;
using Mailbox.Presentation.Menus;

namespace Mailbox.Presentation.Actions.Mail
{
    internal sealed class CreateMailAction(IAuthService authService, IMailService mailService) : IMenuAction
    {
        public string Name => "Nova poruka";

        public bool Execute()
        {
            new NewMessageMenu(mailService, authService.Current).Run();
            return false;
        }
    }
}
