using System.Text.RegularExpressions;

namespace Mailbox.Domain.Validation
{
    public static partial class Validator
    {
        [GeneratedRegex(@"^[a-zA-Z0-9._%+-]+@[a-zA-Z0-9.-]+\.[a-zA-Z]{2,}$", RegexOptions.IgnoreCase)]
        private static partial Regex EmailPattern();
        private static readonly int MinPasswordLength = 8;

        public static bool IsEmailValid(string address)
            => EmailPattern().IsMatch(address);

        public static bool IsPasswordValid(string password)
            => password.Length >= MinPasswordLength 
            && password.Any(char.IsLetter) && password.Any(char.IsDigit);
    }
}
