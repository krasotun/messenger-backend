namespace Messenger.Core.Domain;

public abstract record NonBlankStringValueObject : StringValueObject
{
    protected NonBlankStringValueObject(string value, string fieldName)
        : base(value)
    {
        EnsureNotBlank(value, fieldName);
    }
}
