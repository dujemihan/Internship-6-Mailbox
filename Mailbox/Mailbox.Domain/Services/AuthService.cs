using Mailbox.Data.Entities;
using Mailbox.Domain.Enums;
using Mailbox.Domain.Interfaces.Repositories;
using Mailbox.Domain.Interfaces.Services;
using Mailbox.Domain.Validation;

namespace Mailbox.Domain.Services
{
    internal sealed class AuthService(IUserRepository userRepository) : IAuthService
    {
        public User? Current { get; private set; }

        public ResponseResult Authenticate(string address, string password)
        {
            var user = userRepository.GetByAddress(address);
            if (user is null)
                return new ResponseResult(ResponseResultType.AuthError, "Invalid address or password.");

            throw new NotImplementedException();
        }

        public void Logout() => Current = null;

        public ResponseResult Register(string name, string surname, string address, string password)
        {
            throw new NotImplementedException();
        }
    }
}
