namespace Mailbox.Domain.Records
{
    public sealed record Folder(
        Guid Id,
        string Name,
        int MessageCount,
        Lazy<IReadOnlyList<Message>> Messages);
}

