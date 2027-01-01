using Mailbox.Domain.Validation;
using Mailbox.Presentation.Helpers;
using Mailbox.Presentation.Interfaces;
using Mailbox.Presentation.Menus;

namespace Mailbox.Presentation.Actions.Mail
{
    internal class EditToAction(NewMessageMenu message) : IMenuAction
    {
        public string Name => $"Za: {string.Join(", ", message.To)}";

        public bool Execute()
        {
            PrintHeader();

            while (true)
            {
                var input = Reader.ReadString("Primatelj");

                if (input.Length == 0)
                    return false;

                if (input == "-")
                {
                    message.To.Clear();
                    PrintHeader();
                    continue;
                }

                var existing = message.To.FirstOrDefault(e => string.Equals(e, input, StringComparison.OrdinalIgnoreCase));
                if (existing is not null)
                {
                    message.To.Remove(existing);
                }
                else if (!Validator.IsEmailValid(input))
                {
                    Writer.Error("Unesena adresa nije valjana!");
                    continue;
                }
                else
                {
                    message.To.Add(input);
                }

                PrintHeader();
            }
        }

        private void PrintHeader()
        {
            Console.Clear();
            Console.WriteLine($"Za: {(message.To.Count > 0 ? string.Join(", ", message.To) : "(prazno)")}");
            Console.WriteLine("Unesite adresu za dodavanje/uklanjanje, '-' za brisanje svih, ili prazno za povratak.\n");
        }
    }
}
