using JetBrains.Annotations;
using Messenger.Core.Application;
using Messenger.Core.Domain;
using Messenger.Core.Ports;
using Moq;
using static Messenger.Tests.Application.AccountCommands;

namespace Messenger.Tests.Application;

[TestSubject(typeof(AccountService))]
public class ChangePasswordTests
{
    private readonly Mock<IUserRepository> _repository = new();
    private readonly Mock<IPasswordHasher> _hasher = new();
    private readonly AccountService _accountService;

    public ChangePasswordTests()
    {
        _accountService = new AccountService(_repository.Object, _hasher.Object);
    }

    [Fact]
    public void Should_update_password_with_correct_old_password_and_not_empty_new_password()
    {
        var user = TestUserFactory.Create();
        var changePasswordCommand = CreateChangePasswordCommand();

        _repository.Setup(repo => repo.FindById(user.Id)).Returns(() => user);

        _hasher
            .Setup(hasher => hasher.Verify(changePasswordCommand.OldPassword, user.PasswordHash))
            .Returns(true);
        _hasher
            .Setup(hasher => hasher.Hash(changePasswordCommand.NewPassword))
            .Returns("changedHash");

        _accountService.ChangePassword(user.Id, changePasswordCommand);

        Assert.Equal("changedHash", user.PasswordHash);
    }

    [Fact]
    public void Should_not_update_password_with_incorrect_old_password()
    {
        var user = TestUserFactory.Create();
        var currentPasswordHash = user.PasswordHash;
        var changePasswordCommand = CreateChangePasswordCommand();

        _repository.Setup(repo => repo.FindById(user.Id)).Returns(() => user);
        _hasher
            .Setup(hasher => hasher.Verify(changePasswordCommand.OldPassword, user.PasswordHash))
            .Returns(false);

        var wrongPasswordEx = Assert.Throws<AuthenticationFailedException>(() =>
        {
            _accountService.ChangePassword(user.Id, changePasswordCommand);
        });

        Assert.Equal("Password is incorrect", wrongPasswordEx.Message);
        Assert.Equal(currentPasswordHash, user.PasswordHash);
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void Should_not_update_password_with_empty_new_password(string value)
    {
        var user = TestUserFactory.Create();
        var changePasswordCommand = CreateChangePasswordCommand(newPassword: value);

        _hasher
            .Setup(hasher => hasher.Verify(changePasswordCommand.OldPassword, user.PasswordHash))
            .Returns(true);

        _repository.Setup(repo => repo.FindById(user.Id)).Returns(() => user);
        _hasher.Setup(hasher => hasher.Hash("")).Returns("emptyHash");

        var wrongPasswordEx = Assert.Throws<DomainValidationException>(() =>
        {
            _accountService.ChangePassword(user.Id, changePasswordCommand);
        });

        Assert.Equal("New password is empty", wrongPasswordEx.Message);
    }

    [Fact]
    public void Cannot_update_password_if_user_not_exists()
    {
        var user = TestUserFactory.Create();

        _repository.Setup(repo => repo.FindById(user.Id)).Returns(() => null);

        var changePasswordCommand = CreateChangePasswordCommand();

        var userExistsEx = Assert.Throws<AuthenticationFailedException>(() =>
            _accountService.ChangePassword(user.Id, changePasswordCommand)
        );

        Assert.Equal("User not found", userExistsEx.Message);
    }
}
