using Messenger.Core.Domain;

namespace Messenger.Tests;

public static class TestUserFactory
{
    public static User Create(
        int id = 1,
        string login = "login",
        string firstName = "firstName",
        string lastName = "lastName",
        string? displayName = "displayName",
        string email = "email",
        string phone = "79999999999",
        string passwordHash = "qazxcc8738193",
        string? avatarPath = "img/avatar.png"
    )
    {
        var user = new User(
            new Login(login),
            new FirstName(firstName),
            new LastName(lastName),
            displayName is not null ? new DisplayName(displayName) : null,
            new Email(email),
            new Phone(phone),
            new PasswordHash(passwordHash),
            avatarPath is null ? null : new AvatarPath(avatarPath)
        );
        user.AssignId(id);
        return user;
    }
}
