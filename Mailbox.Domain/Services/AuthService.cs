using Mailbox.Data.Entities;
using Mailbox.Domain.Enums;
using Mailbox.Domain.Interfaces.Repositories;
using Mailbox.Domain.Interfaces.Services;
using Mailbox.Domain.Validation;
using BCryptHash = BCrypt.Net.BCrypt;

namespace Mailbox.Domain.Services
{
    internal sealed class AuthService(IUserRepository userRepository) : IAuthService
    {
        private User? User;
        public Records.User Current => new(User!.Id, User!.Name, User!.Surname, User!.Email);

        public ResponseResult Authenticate(string address, string password)
        {
            const string msgIncorrectUserPass = "Incorrect address or password.";

            if (!Validator.IsEmailValid(address))
                return new ResponseResult(ResponseResultType.AuthError, "Invalid address.");

            var user = userRepository.GetByAddress(address);
            if (user is null)
                return new ResponseResult(ResponseResultType.AuthError, msgIncorrectUserPass);

            if (!BCryptHash.Verify(password, user.Password))
                return new ResponseResult(ResponseResultType.AuthError, msgIncorrectUserPass);

            User = user;
            return new ResponseResult(ResponseResultType.Success);
        }

        public void Logout() => User = null;

        public ResponseResult Register(string name, string surname, string address, string password)
        {
            if (!Validator.IsEmailValid(address))
                return new ResponseResult(ResponseResultType.AuthError, "Invalid address.");

            User user = new User
            {
                Email = address,
                Password = BCryptHash.HashPassword(password),
                Name = name,
                Surname = surname
            };

            return new(userRepository.Add(user));
        }
    }
}
