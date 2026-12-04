namespace Messenger.Core.Domain;

public class DomainValidationException(string message) : Exception(message);
