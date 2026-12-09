using Messenger.Core.Domain;
using Messenger.Core.Ports;

namespace Messenger.Core.Application;

public sealed class AccountService(IUserRepository repository, IPasswordHasher hasher)
{
    public User? FindByLogin(string login) => repository.FindByLogin(login);

    public User SignUp(SignUpCommand command)
    {
        if (repository.FindByLogin(command.Login) is not null)
        {
            throw new ConflictException("Login already exists");
        }

        var user = new User(
            login: new Login(command.Login),
            firstName: new FirstName(command.FirstName),
            lastName: command.LastName,
            displayName: command.DisplayName,
            email: command.Email,
            phone: command.Phone,
            passwordHash: hasher.Hash(command.Password),
            avatarPath: null
        );

        repository.Add(user);

        return user;
    }

    public User SignIn(SignInCommand command)
    {
        var user = FindByLogin(command.Login);

        if (user is null || !hasher.Verify(command.Password, user.PasswordHash))
        {
            throw new AuthenticationFailedException("Invalid login or password");
        }

        return user;
    }

    public User UpdateProfile(int userId, UpdateProfileCommand command)
    {
        var user = repository.FindById(userId)
            ?? throw new AuthenticationFailedException("User not found");

        var userWithSameLogin = repository.FindByLogin(command.Login);

        if (userWithSameLogin is not null && userWithSameLogin.Id != userId)
        {
            throw new ConflictException("Login already exists");
        }

        user.UpdateProfile(
            new Login(command.Login),
            new FirstName(command.FirstName),
            command.LastName,
            command.DisplayName,
            command.Email,
            command.Phone
        );

        return user;
    }

    public void ChangePassword(int userId, ChangePasswordCommand command)
    {
        var user = repository.FindById(userId)
            ?? throw new AuthenticationFailedException("User not found");

        if (!hasher.Verify(command.OldPassword, user.PasswordHash))
        {
            throw new AuthenticationFailedException("Password is incorrect");
        }

        if (string.IsNullOrWhiteSpace(command.NewPassword))
        {
            throw new DomainValidationException("New password is empty");
        }

        user.UpdatePasswordHash(hasher.Hash(command.NewPassword));
    }
}
