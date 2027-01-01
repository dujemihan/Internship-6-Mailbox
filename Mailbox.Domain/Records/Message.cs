namespace Mailbox.Domain.Records
{
    public sealed record Message(
        Guid Id,
        string FromEmail,
        IReadOnlyList<string> ToEmails,
        string? Subject,
        string? Body,
        bool Marked,
        bool IsRead,
        DateTime CreatedAt);
}

