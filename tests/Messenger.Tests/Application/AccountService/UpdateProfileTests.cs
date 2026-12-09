using JetBrains.Annotations;
using Messenger.Core.Application;
using Messenger.Core.Domain;
using Messenger.Core.Ports;
using Moq;
using static Messenger.Tests.Application.AccountCommands;

namespace Messenger.Tests.Application;

[TestSubject(typeof(AccountService))]
public class UpdateProfileTests
{
    private readonly Mock<IUserRepository> _repository = new();
    private readonly Mock<IPasswordHasher> _hasher = new();
    private readonly AccountService _accountService;

    public UpdateProfileTests()
    {
        _accountService = new AccountService(_repository.Object, _hasher.Object);
    }

    [Fact]
    public void Should_update_profile_with_valid_data()
    {
        var user = TestUserFactory.Create();
        var updateProfileCommand = CreateUpdateProfileCommand();

        _repository.Setup(repo => repo.FindById(user.Id)).Returns(user);

        var result = _accountService.UpdateProfile(user.Id, updateProfileCommand);

        Assert.Equal("updated_new", user.Login.Value);
        Assert.Equal("updated_firstName", user.FirstName.Value);
        Assert.Equal("updated_lastName", user.LastName);
        Assert.Equal("updated_displayName", user.DisplayName);
        Assert.Equal("updated_email", user.Email);
        Assert.Equal("updated_phone", user.Phone);

        Assert.Same(user, result);
    }

    [Fact]
    public void Should_update_profile_with_same_login()
    {
        var user = TestUserFactory.Create();
        var updateProfileCommand = CreateUpdateProfileCommand(login: user.Login.Value);

        _repository.Setup(repo => repo.FindById(user.Id)).Returns(user);

        var result = _accountService.UpdateProfile(user.Id, updateProfileCommand);

        Assert.Equal("login", user.Login.Value);
        Assert.Equal("updated_firstName", user.FirstName.Value);
        Assert.Equal("updated_lastName", user.LastName);
        Assert.Equal("updated_displayName", user.DisplayName);
        Assert.Equal("updated_email", user.Email);
        Assert.Equal("updated_phone", user.Phone);

        Assert.Same(user, result);
    }

    [Fact]
    public void Cannot_update_profile_if_new_login_exists()
    {
        var firstUser = TestUserFactory.Create(id: 1, login: "firstUser");
        _repository.Setup(repo => repo.FindByLogin(firstUser.Login.Value)).Returns(firstUser);

        var secondUser = TestUserFactory.Create(id: 2, login: "secondUser");
        _repository.Setup(repo => repo.FindById(secondUser.Id)).Returns(secondUser);

        var updateProfileCommand = CreateUpdateProfileCommand(login: firstUser.Login.Value);

        var loginExistsEx = Assert.Throws<ConflictException>(() =>
            _accountService.UpdateProfile(secondUser.Id, updateProfileCommand)
        );

        Assert.Equal("Login already exists", loginExistsEx.Message);
    }

    [Fact]
    public void Cannot_update_profile_if_user_not_exists()
    {
        var user = TestUserFactory.Create();

        _repository.Setup(repo => repo.FindById(user.Id)).Returns(() => null);

        var updateProfileCommand = CreateUpdateProfileCommand(login: user.Login.Value);

        var loginExistsEx = Assert.Throws<AuthenticationFailedException>(() =>
            _accountService.UpdateProfile(user.Id, updateProfileCommand)
        );

        Assert.Equal("User not found", loginExistsEx.Message);
    }
}
