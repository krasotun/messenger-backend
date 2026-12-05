using JetBrains.Annotations;
using Messenger.Core.Application;
using Messenger.Core.Domain;
using Messenger.Core.Ports;
using Moq;

namespace Messenger.Tests.Application;

[TestSubject(typeof(AccountService))]
public class AccountServiceTests
{
    private readonly Mock<IUserRepository> _repository = new();
    private readonly Mock<IPasswordHasher> _hasher = new();
    private readonly AccountService _accountService;

    public AccountServiceTests()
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

    [Fact]
    public void New_user_is_stored_with_hashed_password()
    {
        _hasher.Setup(hasher => hasher.Hash("secret")).Returns("hash");

        var addedUsers = new List<User>();

        _repository.Setup(r => r.Add(It.IsAny<User>())).Callback<User>(addedUsers.Add);

        var signUpCommand = CreateSignUpCommand();

        _accountService.SignUp(signUpCommand);

        var added = Assert.Single(addedUsers);

        Assert.Equal("new", added.Login);
        Assert.Equal("hash", added.PasswordHash);
    }

    [Fact]
    public void Taken_login_is_rejected_on_registration()
    {
        _hasher.Setup(hasher => hasher.Hash("secret")).Returns("hash");

        var user = TestUserFactory.Create();
        _repository.Setup(repository => repository.FindByLogin("login")).Returns(user);

        Assert.Throws<ConflictException>(() =>
            _accountService.SignUp(CreateSignUpCommand(login: "login"))
        );

        _repository.Verify(repository => repository.Add(It.IsAny<User>()), Times.Never);
    }

    private static SignUpCommand CreateSignUpCommand(
        string login = "new",
        string firstName = "firstName",
        string lastName = "lastName",
        string? displayName = null,
        string email = "email",
        string phone = "79999999999",
        string password = "secret"
    ) => new(login, firstName, lastName, displayName, email, phone, password);
}
