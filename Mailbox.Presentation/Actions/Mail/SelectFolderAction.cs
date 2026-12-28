using Mailbox.Domain.Interfaces.Services;
using Mailbox.Presentation.Interfaces;
using Mailbox.Presentation.Menus;

namespace Mailbox.Presentation.Actions.Mail
{
    internal sealed class SelectFolderAction(IAuthService authService, IMailService mailService) : IMenuAction
    {
        public string Name => "Moji mailovi";

        public bool Execute()
        {
            new FolderMenu(authService, mailService).Run();
            return false;
        }
    }
}
