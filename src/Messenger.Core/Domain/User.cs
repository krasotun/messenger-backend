namespace Messenger.Core.Domain;

public class User
{
    public int Id { get; private set; }
    public string Login { get; }
    public string FirstName { get; private set; }
    public string LastName { get; private set; }
    public string? DisplayName { get; private set; }
    public string Email { get; private set; }
    public string Phone { get; private set; }
    public string PasswordHash { get; private set; }
    public string? AvatarPath { get; private set; }

    public User(
        string login,
        string firstName,
        string lastName,
        string? displayName,
        string email,
        string phone,
        string passwordHash,
        string? avatarPath
    )
    {
        if (string.IsNullOrWhiteSpace(login))
            throw new DomainValidationException($"{nameof(login)} must not be empty");

        if (string.IsNullOrWhiteSpace(passwordHash))
            throw new DomainValidationException($"{nameof(passwordHash)} must not be empty");

        if (string.IsNullOrWhiteSpace(email))
            throw new DomainValidationException($"{nameof(email)} must not be empty");

        if (string.IsNullOrWhiteSpace(phone))
            throw new DomainValidationException($"{nameof(phone)} must not be empty");

        if (string.IsNullOrWhiteSpace(firstName))
            throw new DomainValidationException($"{nameof(firstName)} must not be empty");

        if (string.IsNullOrWhiteSpace(lastName))
            throw new DomainValidationException($"{nameof(lastName)} must not be empty");

        Login = login;
        FirstName = firstName;
        LastName = lastName;
        DisplayName = displayName;
        Email = email;
        Phone = phone;
        PasswordHash = passwordHash;
        AvatarPath = avatarPath;
    }

    internal void AssignId(int id)
    {
        Id = id;
    }
}
