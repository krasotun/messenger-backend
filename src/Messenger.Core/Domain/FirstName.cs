namespace Messenger.Core.Domain;

public sealed record FirstName : NonBlankStringValueObject
{
    public FirstName(string value)
        : base(value, "firstName") { }
}
