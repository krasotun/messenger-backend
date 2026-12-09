using Messenger.Core.Application;

namespace Messenger.Tests.Application;

internal static class AccountCommands
{
    public static SignUpCommand CreateSignUpCommand(
        string login = "new",
        string firstName = "firstName",
        string lastName = "lastName",
        string? displayName = null,
        string email = "email",
        string phone = "79999999999",
        string password = "secret"
    ) => new(login, firstName, lastName, displayName, email, phone, password);

    public static SignInCommand CreateSignInCommand(
        string login = "login",
        string password = "password"
    ) => new(login, password);

    public static UpdateProfileCommand CreateUpdateProfileCommand(
        string login = "updated_new",
        string firstName = "updated_firstName",
        string lastName = "updated_lastName",
        string? displayName = "updated_displayName",
        string email = "updated_email",
        string phone = "updated_phone"
    ) => new(login, firstName, lastName, displayName, email, phone);

    public static ChangePasswordCommand CreateChangePasswordCommand(
        string oldPassword = "oldPassword",
        string newPassword = "newPassword"
    ) => new(oldPassword, newPassword);
}
