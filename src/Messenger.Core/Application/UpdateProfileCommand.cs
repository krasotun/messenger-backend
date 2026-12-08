namespace Messenger.Core.Application;

public record UpdateProfileCommand(
    string FirstName,
    string LastName,
    string? DisplayName,
    string Login,
    string Email,
    string Phone
);
