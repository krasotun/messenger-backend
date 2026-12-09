using JetBrains.Annotations;
using Messenger.Core.Domain;

namespace Messenger.Tests.Domain;

[TestSubject(typeof(User))]
public class UserTests
{
    [Fact]
    public void User_with_valid_data_can_be_created()
    {
        var user = TestUserFactory.Create();

        Assert.Equal("login", user.Login.Value);
        Assert.Equal("firstName", user.FirstName.Value);

        var nullUser = TestUserFactory.Create(displayName: null);

        Assert.Null(nullUser.DisplayName);
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void Required_fields_cannot_be_empty_or_whitespace(string value)
    {
        AssertFieldIsRejected(() => TestUserFactory.Create(login: value), "login");
        AssertFieldIsRejected(() => TestUserFactory.Create(passwordHash: value), "passwordHash");
        AssertFieldIsRejected(() => TestUserFactory.Create(email: value), "email");
        AssertFieldIsRejected(() => TestUserFactory.Create(phone: value), "phone");
        AssertFieldIsRejected(() => TestUserFactory.Create(firstName: value), "firstName");
        AssertFieldIsRejected(() => TestUserFactory.Create(lastName: value), "lastName");

        void AssertFieldIsRejected(Func<User> makeUser, string fieldName)
        {
            var ex = Assert.Throws<DomainValidationException>(() => makeUser());
            Assert.Contains(fieldName, ex.Message);
        }
    }
}
