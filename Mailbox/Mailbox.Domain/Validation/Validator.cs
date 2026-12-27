using System.Text.RegularExpressions;

namespace Mailbox.Domain.Validation
{
    internal static partial class Validator
    {
        [GeneratedRegex(@"^[a-zA-Z0-9._%+-]+@[a-zA-Z0-9.-]+\.[a-zA-Z]{2,}$", RegexOptions.IgnoreCase)]
        private static partial Regex EmailPattern();

        internal static bool IsEmailValid(string address)
            => EmailPattern().IsMatch(address);
    }
}
