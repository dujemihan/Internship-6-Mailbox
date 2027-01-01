namespace Mailbox.Domain.Enums;

public enum ResponseResultType
{
    Success,
    AuthError,
    ValidationError,
    DatabaseError,
    NotFound,
    NoChanges
};