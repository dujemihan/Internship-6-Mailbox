using Mailbox.Domain.Interfaces.Services;
using Mailbox.Domain.Validation;
using Mailbox.Presentation.Helpers;
using Mailbox.Presentation.Interfaces;
using System.Security.Cryptography;

namespace Mailbox.Presentation.Actions.Auth
{
    internal class RegisterAction(IAuthService authService) : IMenuAction
    {
        private readonly IAuthService _authService = authService;
        public string Name => "Registracija";

        public bool Execute()
        {
            Console.Clear();

            var email = Reader.ReadRequiredCond("Unesite adresu e-pošte",
                Validator.IsEmailValid, "Unesena adresa nije valjana!");
            var password = Reader.ReadRequiredCondHidden("Unesite novu lozinku",
                Validator.IsPasswordValid, "Lozinka mora imati 8 znakova, jedno slovo i broj!");
            var name = Reader.ReadRequiredString("Unesite ime");
            var surname = Reader.ReadRequiredString("Unesite prezime");

            while (true)
            {
                var captcha = GenerateCaptcha();
                Console.WriteLine(captcha);
                var input = Reader.ReadString("Unesite captchu");

                if (!input.SequenceEqual(captcha))
                    Writer.Error("Pogrešna captcha, pokušajte ponovno!");
                else
                    break;
            }

            var result = _authService.Register(name, surname, email, password);
            if (!result.IsSuccess)
                Writer.Error($"Pogreška pri registraciji: {result.Message}");
            else
                Console.WriteLine("Registracija uspješna!");

            Reader.PressAnyKey();

            return false;
        }

        private static string GenerateCaptcha()
        {
            const int length = 5;
            const string letters = "ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz";
            const string digits = "0123456789";
            const string specials = "!@#$%&*?";
            const string all = letters + digits + specials;

            while (true)
            {
                string captcha = RandomNumberGenerator.GetString(all, length);
                if (captcha.Any(letters.Contains) &&
                    captcha.Any(digits.Contains) &&
                    captcha.Any(specials.Contains))
                    return captcha;
            }
        }
    }
}
