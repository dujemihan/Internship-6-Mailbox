namespace Mailbox.Domain.Records
{
    public sealed record User(Guid Id, string Name, string Surname, string Email);
}
