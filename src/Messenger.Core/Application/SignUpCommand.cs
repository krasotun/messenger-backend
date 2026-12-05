namespace Messenger.Core.Application;

public record SignUpCommand(
    string Login,
    string FirstName,
    string LastName,
    string? DisplayName,
    string Email,
    string Phone,
    string Password
);
