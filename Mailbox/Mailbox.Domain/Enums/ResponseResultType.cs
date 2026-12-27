namespace Mailbox.Domain.Enums;

public enum ResponseResultType
{
    Success,
    AuthError,
    ValidationError,
    DatabaseError,
    NoChanges
};