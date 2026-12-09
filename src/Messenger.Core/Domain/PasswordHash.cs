namespace Messenger.Core.Domain;

public sealed record PasswordHash : NonBlankStringValueObject
{
    public PasswordHash(string value)
        : base(value, "passwordHash") { }
}
