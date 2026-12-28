using Mailbox.Domain.Factories;
using Mailbox.Presentation.Menus;
using System.Text;

namespace Mailbox.Presentation
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.InputEncoding = Encoding.UTF8;
            Console.OutputEncoding = Encoding.UTF8;

            var authService = DbContext.CreateAuthService();
            var menu = new AuthMenu(authService);
            menu.Run();
        }
    }
}
