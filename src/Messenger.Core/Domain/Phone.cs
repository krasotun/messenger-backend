namespace Messenger.Core.Domain;

public sealed record Phone : NonBlankStringValueObject
{
    public Phone(string value)
        : base(value, "phone") { }
}
