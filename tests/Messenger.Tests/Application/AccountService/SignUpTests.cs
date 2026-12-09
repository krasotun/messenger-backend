using JetBrains.Annotations;
using Messenger.Core.Application;
using Messenger.Core.Domain;
using Messenger.Core.Ports;
using Moq;
using static Messenger.Tests.Application.AccountCommands;

namespace Messenger.Tests.Application;

[TestSubject(typeof(AccountService))]
public class SignUpTests
{
    private readonly Mock<IUserRepository> _repository = new();
    private readonly Mock<IPasswordHasher> _hasher = new();
    private readonly AccountService _accountService;

    public SignUpTests()
    {
        _accountService = new AccountService(_repository.Object, _hasher.Object);
    }

    [Fact]
    public void New_user_is_stored_with_hashed_password()
    {
        _hasher.Setup(hasher => hasher.Hash("secret")).Returns(new PasswordHash("hash"));

        var addedUsers = new List<User>();

        _repository.Setup(r => r.Add(It.IsAny<User>())).Callback<User>(addedUsers.Add);

        var signUpCommand = CreateSignUpCommand();

        _accountService.SignUp(signUpCommand);

        var added = Assert.Single(addedUsers);

        Assert.Equal("new", added.Login.Value);
        Assert.Equal("hash", added.PasswordHash.Value);
        Assert.Null(added.AvatarPath);
    }

    [Fact]
    public void Taken_login_is_rejected_on_registration()
    {
        var user = TestUserFactory.Create();
        _repository.Setup(repository => repository.FindByLogin("login")).Returns(user);

        var loginExistsEx = Assert.Throws<ConflictException>(() =>
            _accountService.SignUp(CreateSignUpCommand(login: "login"))
        );

        _repository.Verify(repository => repository.Add(It.IsAny<User>()), Times.Never);
        Assert.Equal("Login already exists", loginExistsEx.Message);
    }
}
