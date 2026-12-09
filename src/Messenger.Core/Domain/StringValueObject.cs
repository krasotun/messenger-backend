namespace Messenger.Core.Domain;

public abstract record StringValueObject(string Value)
{
    public string Value { get; } = Value;

    protected static void EnsureNotBlank(string value, string fieldName)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            throw new DomainValidationException($"{fieldName} must not be empty");
        }
    }
};
