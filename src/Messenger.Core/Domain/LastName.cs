namespace Messenger.Core.Domain;

public sealed record LastName : NonBlankStringValueObject
{
    public LastName(string value)
        : base(value, "lastName") { }
}
