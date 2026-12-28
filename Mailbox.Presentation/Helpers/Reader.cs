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
    }
}
