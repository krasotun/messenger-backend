using Messenger.Core.Domain;

namespace Messenger.Tests;

public static class TestUserFactory
{
    public static User Create(
        string login = "login",
        string firstName = "firstName",
        string lastName = "lastName",
        string? displayName = "displayName",
        string email = "email",
        string phone = "79999999999",
        string passwordHash = "qazxcc8738193",
        string? avatarPath = "img/avatar.png"
    ) => new(login, firstName, lastName, displayName, email, phone, passwordHash, avatarPath);
}
