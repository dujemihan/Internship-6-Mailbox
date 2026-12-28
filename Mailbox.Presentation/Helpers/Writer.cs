namespace Mailbox.Presentation.Helpers
{
    internal static class Writer
    {
        public static void Error(string? message)
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine(message);
            Console.ResetColor();
        }
    }
}
