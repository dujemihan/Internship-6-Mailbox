using Mailbox.Domain.Interfaces.Services;
using Mailbox.Presentation.Actions;
using Mailbox.Presentation.Actions.Mail;
using Mailbox.Presentation.Interfaces;

namespace Mailbox.Presentation.Menus
{
    internal sealed class FolderMenu(IAuthService authService, IMailService mailService) : Menu
    {
        protected override string? Title => "Moji mailovi";

        protected override Dictionary<string, IMenuAction> BuildOptions()
        {
            var folders = mailService.GetFolders(authService.Current.Email);
            var options = new MenuOptions();

            for (int i = 0; i < folders.Count; i++)
                options.AddOption((i + 1).ToString(), new ViewFolderAction(mailService, folders[i]));

            return options
                .AddOption("0", new ExitAction("Natrag"))
                .Build();
        }
    }
}

