using Messenger.Core.Domain;

namespace Messenger.Tests.Domain;

public class LoginTests
{
    [Fact]
    public void Logins_with_the_same_text_are_equal()
    {
        Assert.Equal(new Login("alice"), new Login("alice"));
        Assert.True(new Login("alice") == new Login("alice"));
    }

    [Fact]
    public void Logins_with_different_text_are_not_equal()
    {
        Assert.NotEqual(new Login("alice"), new Login("bob"));
        Assert.False(new Login("alice") == new Login("bob"));
    }
}
