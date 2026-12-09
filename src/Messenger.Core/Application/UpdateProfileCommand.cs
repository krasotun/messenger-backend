namespace Messenger.Core.Application;

public record UpdateProfileCommand(
    string Login,
    string FirstName,
    string LastName,
    string? DisplayName,
    string Email,
    string Phone
);
