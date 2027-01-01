using System.Text;

namespace Mailbox.Presentation.Helpers
{
    internal static class Reader
    {
        public static void PressAnyKey()
        {
            Console.WriteLine("Pritisnite bilo koju tipku...");
            Console.ReadKey(intercept: true);
        }

        public static string ReadString(
            string prompt,
            bool required = false,
            bool hidden = false,
            Func<string, bool>? condition = null,
            string? errorMsg = null,
            string fallback = "")
        {
            while (true)
            {
                var input = hidden
                    ? ReadLineHidden(prompt)
                    : ReadLine(prompt);

                if (required && string.IsNullOrWhiteSpace(input))
                {
                    Writer.Error(errorMsg ?? "Unos ne smije biti prazan!");
                    continue;
                }

                if (condition is not null && !condition(input))
                {
                    Writer.Error(errorMsg ?? "Unos nije valjan!");
                    continue;
                }

                return string.IsNullOrWhiteSpace(input) ? fallback : input;
            }
        }

        private static string ReadLine(string prompt)
        {
            Console.Write($"{prompt}: ");
            return Console.ReadLine()?.Trim() ?? "";
        }

        private static string ReadLineHidden(string prompt)
        {
            Console.Write($"{prompt}: ");
            StringBuilder sb = new();

            while (true)
            {
                var cki = Console.ReadKey(true);

                if (cki.Key == ConsoleKey.Enter)
                {
                    Console.WriteLine();
                    break;
                }
                else if (cki.Key == ConsoleKey.Backspace)
                {
                    if (sb.Length > 0)
                    {
                        sb.Remove(sb.Length - 1, 1);
                        Console.Write("\b \b");
                    }
                }
                else if (!char.IsControl(cki.KeyChar))
                {
                    sb.Append(cki.KeyChar);
                    Console.Write('*');
                }
            }

            return sb.ToString();
        }
    }
}
