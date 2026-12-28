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

        public static string ReadString(string prompt)
        {
            Console.Write($"{prompt}: ");
            return Console.ReadLine()?.Trim() ?? "";
        }

        public static string ReadRequiredString(string prompt,
            string? blankMsg = "Unos ne smije biti prazan!")
        {
            while (true)
            {
                var input = ReadString(prompt);
                if (string.IsNullOrWhiteSpace(input))
                    Writer.Error(blankMsg);
                else
                    return input;
            }
        }

        public static string ReadRequiredCond(string prompt, Func<string, bool> condition,
            string? invalidMsg = "Unos nije valjan!")
        {
            while (true)
            {
                var input = ReadRequiredString(prompt, invalidMsg);
                if (!condition(input))
                    Writer.Error(invalidMsg);
                else
                    return input;
            }
        }

        public static string ReadStringHidden(string prompt)
        {
            Console.Write($"{prompt}: ");
            StringBuilder sb = new();

            ConsoleKeyInfo cki;
            while (true)
            {
                cki = Console.ReadKey(true);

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

        public static string ReadRequiredStringHidden(string prompt,
            string? blankMsg = "Unos ne smije biti prazan!")
        {
            while (true)
            {
                var input = ReadStringHidden(prompt);
                if (string.IsNullOrWhiteSpace(input))
                    Writer.Error(blankMsg);
                else
                    return input;
            }
        }

        public static string ReadRequiredCondHidden(string prompt, Func<string, bool> condition,
            string? invalidMsg = "Unos nije valjan!")
        {
            while (true)
            {
                var input = ReadRequiredStringHidden(prompt, invalidMsg);
                if (!condition(input))
                    Writer.Error(invalidMsg);
                else
                    return input;
            }
        }
    }
}
