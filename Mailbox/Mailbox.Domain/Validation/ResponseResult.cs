using Mailbox.Domain.Enums;

namespace Mailbox.Domain.Validation
{
    public sealed class ResponseResult
    {
        public ResponseResultType Type { get; }
        public string? Message { get; }
        public bool IsSuccess => Type == ResponseResultType.Success;

        internal ResponseResult(ResponseResultType type, string? message = null)
        {
            Type = type;
            Message = message;
        }
    }
}
