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

    [Fact]
    public void Should_update_profile_with_valid_data()
    {
        var user = TestUserFactory.Create();
        var updateProfileCommand = CreateUpdateProfileCommand();

        _repository.Setup(repo => repo.FindById(user.Id)).Returns(user);

        _accountService.UpdateProfile(user.Id, updateProfileCommand);

        Assert.Equal("updated_firstName", user.FirstName);
        Assert.Equal("updated_email", user.Email);
        Assert.Equal("updated_new", user.Login);
    }

    [Fact]
    public void Cannot_update_profile_if_new_login_exists()
    {
        var firstUser = TestUserFactory.Create(id: 1, login: "firstUser");
        _repository.Setup(repo => repo.FindByLogin(firstUser.Login)).Returns(firstUser);

        var secondUser = TestUserFactory.Create(id: 2, login: "secondUser");
        _repository.Setup(repo => repo.FindById(secondUser.Id)).Returns(secondUser);

        var updateProfileCommand = CreateUpdateProfileCommand(login: firstUser.Login);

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

        var updateProfileCommand = CreateUpdateProfileCommand(login: user.Login);

        var loginExistsEx = Assert.Throws<AuthenticationFailedException>(() =>
            _accountService.UpdateProfile(user.Id, updateProfileCommand)
        );

        Assert.Equal("User not found", loginExistsEx.Message);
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
    }

    [Fact]
    public void Should_not_update_password_with_empty_new_password()
    {
        var user = TestUserFactory.Create();
        var changePasswordCommand = CreateChangePasswordCommand(newPassword: "");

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

    private static SignUpCommand CreateSignUpCommand(
        string login = "new",
        string firstName = "firstName",
        string lastName = "lastName",
        string? displayName = null,
        string email = "email",
        string phone = "79999999999",
        string password = "secret"
    ) => new(login, firstName, lastName, displayName, email, phone, password);

    private static SignInCommand CreateSignInCommand(
        string login = "login",
        string password = "password"
    ) => new(login, password);

    private static UpdateProfileCommand CreateUpdateProfileCommand(
        string login = "updated_new",
        string firstName = "updated_firstName",
        string lastName = "updated_lastName",
        string? displayName = null,
        string email = "updated_email",
        string phone = "79999999998"
    ) => new(login, firstName, lastName, displayName, email, phone);

    private static ChangePasswordCommand CreateChangePasswordCommand(
        string oldPassword = "oldPassword",
        string newPassword = "newPassword"
    ) => new(oldPassword, newPassword);
}
