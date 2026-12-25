using Mailbox.Data.Entities;
using Mailbox.Domain.Interfaces.Services;
using Mailbox.Domain.Validation;

namespace Mailbox.Domain.Services
{
    public class AuthService : IAuthService
    {
        public User? Current { get; private set; }

        public ResponseResult Authenticate(string address, string password)
        {
            throw new NotImplementedException();
        }

        public void Logout() => Current = null;

        public ResponseResult Register(string name, string surname, string address, string password)
        {
            throw new NotImplementedException();
        }
    }
}
