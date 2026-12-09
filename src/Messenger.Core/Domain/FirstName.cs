namespace Messenger.Core.Domain;

public record FirstName
{
    public string Value { get; }

    public FirstName(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            throw new DomainValidationException($"{nameof(value)} must not be empty");
        }

        Value = value;
    }
};
