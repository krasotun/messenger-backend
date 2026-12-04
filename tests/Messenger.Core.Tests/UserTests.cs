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

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void Required_fields_cannot_be_empty_or_whitespace(string value)
    {
        AssertFieldIsRejected(() => NewUser(login: value), "login");
        AssertFieldIsRejected(() => NewUser(passwordHash: value), "passwordHash");
        AssertFieldIsRejected(() => NewUser(email: value), "email");
        AssertFieldIsRejected(() => NewUser(phone: value), "phone");
        AssertFieldIsRejected(() => NewUser(firstName: value), "firstName");
        AssertFieldIsRejected(() => NewUser(lastName: value), "lastName");

        void AssertFieldIsRejected(Func<User> makeUser, string fieldName)
        {
            var ex = Assert.Throws<DomainValidationException>(() => makeUser());
            Assert.Contains(fieldName, ex.Message);
        }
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
