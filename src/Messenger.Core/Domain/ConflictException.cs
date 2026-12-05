namespace Messenger.Core.Domain;

public class ConflictException(string message) : Exception(message) { }
