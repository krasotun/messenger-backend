using Messenger.Core.Domain;
using Messenger.Core.Ports;

namespace Messenger.Core.Application;

#pragma warning disable CS9113
public sealed class AccountService(IUserRepository repository, IPasswordHasher hasher)
{
    public User? FindByLogin(string login) => repository.FindByLogin(login);

    public User SignUp(SignUpCommand command)
    {
        if (repository.FindByLogin(command.Login) is not null)
        {
            throw new ConflictException("Login already exists");
        }

        var passwordHash = hasher.Hash(command.Password);

        var user = new User(
            login: command.Login,
            firstName: command.FirstName,
            lastName: command.LastName,
            displayName: command.DisplayName,
            email: command.Email,
            phone: command.Phone,
            passwordHash: passwordHash,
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

    public User? UpdateProfile(int userId, UpdateProfileCommand command)
    {
        var user = repository.FindById(userId);
        var userWithSameLogin = repository.FindByLogin(command.Login);

        if (userWithSameLogin is not null && userWithSameLogin.Id != userId)
        {
            throw new ConflictException("Login already exists");
        }

        user?.UpdateProfile(
            command.Login,
            command.FirstName,
            command.LastName,
            command.DisplayName,
            command.Email,
            command.Phone
        );

        return user;
    }
};
