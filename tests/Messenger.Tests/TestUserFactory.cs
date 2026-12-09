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
            lastName,
            displayName,
            email,
            phone,
            passwordHash,
            avatarPath
        );
        user.AssignId(id);
        return user;
    }
}
