namespace Messenger.Core.Domain;

public class AuthenticationFailedException(string message) : Exception(message) { }
