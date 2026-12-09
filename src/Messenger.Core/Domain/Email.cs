namespace Messenger.Core.Domain;

public sealed record Email : NonBlankStringValueObject
{
    public Email(string value)
        : base(value, "email") { }
}
