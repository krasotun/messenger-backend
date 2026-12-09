namespace Messenger.Core.Domain;

public sealed record Login : NonBlankStringValueObject
{
    public Login(string value)
        : base(value, "login") { }
}
