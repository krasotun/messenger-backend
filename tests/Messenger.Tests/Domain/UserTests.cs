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
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void Required_fields_cannot_be_empty_or_whitespace(string? value)
    {
        AssertFieldIsRejected(() => TestUserFactory.Create(login: value!), "login");
        AssertFieldIsRejected(() => TestUserFactory.Create(passwordHash: value!), "passwordHash");
        AssertFieldIsRejected(() => TestUserFactory.Create(email: value!), "email");
        AssertFieldIsRejected(() => TestUserFactory.Create(phone: value!), "phone");
        AssertFieldIsRejected(() => TestUserFactory.Create(firstName: value!), "firstName");
        AssertFieldIsRejected(() => TestUserFactory.Create(lastName: value!), "lastName");

        void AssertFieldIsRejected(Func<User> makeUser, string fieldName)
        {
            var ex = Assert.Throws<DomainValidationException>(() => makeUser());
            Assert.Equal($"{fieldName} must not be empty", ex.Message);
        }
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData("  example  ")]
    public void Optional_values_preserve_the_input(string? text)
    {
        var user = TestUserFactory.Create(displayName: text, avatarPath: text);

        Assert.Equal(text, user.DisplayName?.Value);
        Assert.Equal(text, user.AvatarPath?.Value);
    }

    [Fact]
    public void Logins_can_be_used_as_dictionary_keys()
    {
        var entries = new Dictionary<Login, int> { [new Login("alice")] = 1 };

        Assert.Equal(1, entries[new Login("alice")]);
        Assert.False(entries.ContainsKey(new Login("bob")));
    }

    [Fact]
    public void First_and_last_names_with_the_same_text_are_distinct()
    {
        Assert.NotEqual<StringValueObject>(new FirstName("Lee"), new LastName("Lee"));
    }
}
