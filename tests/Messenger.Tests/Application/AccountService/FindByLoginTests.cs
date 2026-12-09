using JetBrains.Annotations;
using Messenger.Core.Application;
using Messenger.Core.Ports;
using Moq;

namespace Messenger.Tests.Application;

[TestSubject(typeof(AccountService))]
public class FindByLoginTests
{
    private readonly Mock<IUserRepository> _repository = new();
    private readonly Mock<IPasswordHasher> _hasher = new();
    private readonly AccountService _accountService;

    public FindByLoginTests()
    {
        _accountService = new AccountService(_repository.Object, _hasher.Object);
    }

    [Fact]
    public void User_is_found_by_login_through_service()
    {
        var user = TestUserFactory.Create();

        _repository.Setup(repository => repository.FindByLogin("login")).Returns(user);

        var foundUser = _accountService.FindByLogin("login");

        Assert.Same(user, foundUser);
    }
}
