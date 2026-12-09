namespace Messenger.Core.Domain;

public sealed record Login
{
    public string Value { get; }

    public Login(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            throw new DomainValidationException($"login must not be empty");
        }

        Value = value;
    }
};
