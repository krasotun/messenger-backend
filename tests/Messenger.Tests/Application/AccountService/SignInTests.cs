using JetBrains.Annotations;
using Messenger.Core.Application;
using Messenger.Core.Domain;
using Messenger.Core.Ports;
using Moq;
using static Messenger.Tests.Application.AccountCommands;

namespace Messenger.Tests.Application;

[TestSubject(typeof(AccountService))]
public class SignInTests
{
    private readonly Mock<IUserRepository> _repository = new();
    private readonly Mock<IPasswordHasher> _hasher = new();
    private readonly AccountService _accountService;

    public SignInTests()
    {
        _accountService = new AccountService(_repository.Object, _hasher.Object);
    }

    [Fact]
    public void Returns_user_when_login_and_password_are_correct()
    {
        var user = TestUserFactory.Create();
        var signInCommand = CreateSignInCommand();

        _repository.Setup(repository => repository.FindByLogin(signInCommand.Login)).Returns(user);
        _hasher
            .Setup(hasher => hasher.Verify(signInCommand.Password, user.PasswordHash))
            .Returns(true);

        Assert.Same(user, _accountService.SignIn(signInCommand));
    }

    [Fact]
    public void Throws_error_on_incorrect_login_when_sign_in()
    {
        var signInCommand = CreateSignInCommand();

        _repository
            .Setup(repository => repository.FindByLogin(signInCommand.Login))
            .Returns((User?)null);

        var incorrectLoginEx = Assert.Throws<AuthenticationFailedException>(() =>
            _accountService.SignIn(signInCommand)
        );

        Assert.Equal("Invalid login or password", incorrectLoginEx.Message);
    }

    [Fact]
    public void Throws_error_on_incorrect_password_when_sign_in()
    {
        var user = TestUserFactory.Create();

        var signInCommand = CreateSignInCommand();

        _repository.Setup(repository => repository.FindByLogin(signInCommand.Login)).Returns(user);
        _hasher
            .Setup(hasher => hasher.Verify(signInCommand.Password, user.PasswordHash))
            .Returns(false);

        var incorrectPasswordEx = Assert.Throws<AuthenticationFailedException>(() =>
            _accountService.SignIn(signInCommand)
        );

        Assert.Equal("Invalid login or password", incorrectPasswordEx.Message);
    }
}
