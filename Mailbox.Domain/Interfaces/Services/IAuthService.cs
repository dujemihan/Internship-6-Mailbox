using Mailbox.Data.Entities;
using Mailbox.Domain.Validation;

namespace Mailbox.Domain.Interfaces.Services
{
    public interface IAuthService
    {
        public Records.User Current { get; }
        public ResponseResult Register(string name, string surname,
            string address, string password);
        public ResponseResult Authenticate(string address, string password);
        public void Logout();
    }
}
