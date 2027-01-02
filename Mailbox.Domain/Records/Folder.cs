namespace Mailbox.Domain.Records
{
    public sealed record Folder(
        Guid Id,
        string Name,
        int MessageCount,
        int UnreadCount,
        Lazy<IReadOnlyList<Message>> Messages);
}

