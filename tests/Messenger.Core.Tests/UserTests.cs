using Messenger.Core.Domain;

namespace Messenger.Core.Tests;

public class UserTests
{
    [Fact]
    public void User_with_valid_data_can_be_created()
    {
        var user = NewUser();

        Assert.Equal("login", user.Login);
        Assert.Equal("firstName", user.FirstName);

        var nullUser = NewUser(displayName: null);

        Assert.Null(nullUser.DisplayName);
    }

    [Fact]
    public void Empty_login_is_not_allowed()
    {
        var exception = Assert.Throws<DomainValidationException>(() =>
        {
            NewUser(login: "");
        });

        Assert.Contains("login must not be empty", exception.Message);
    }

    [Fact]
    public void First_name_from_whitespaces_is_not_allowed()
    {
        var exception = Assert.Throws<DomainValidationException>(() =>
        {
            NewUser(firstName: "   ");
        });

        Assert.Contains("firstName must not be empty", exception.Message);
    }

    private static User NewUser(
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
