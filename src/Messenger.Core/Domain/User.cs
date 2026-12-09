namespace Messenger.Core.Domain;

public class User
{
    public int Id { get; private set; }
    public string Login { get; private set; }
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
        ValidateProfileFields(login, firstName, lastName, displayName, email, phone);

        ValidatePasswordHashField(passwordHash);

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

    internal void UpdateProfile(
        string login,
        string firstName,
        string lastName,
        string? displayName,
        string email,
        string phone
    )
    {
        ValidateProfileFields(login, firstName, lastName, displayName, email, phone);
        Login = login;
        FirstName = firstName;
        LastName = lastName;
        DisplayName = displayName;
        Email = email;
        Phone = phone;
    }

    internal void UpdatePasswordHash(string passwordHash)
    {
        ValidatePasswordHashField(passwordHash);
        PasswordHash = passwordHash;
    }

    private static void ValidatePasswordHashField(string passwordHash)
    {
        if (string.IsNullOrWhiteSpace(passwordHash))
            throw new DomainValidationException($"{nameof(passwordHash)} must not be empty");
    }

    private static void ValidateProfileFields(
        string login,
        string firstName,
        string lastName,
        string? displayName,
        string email,
        string phone
    )
    {
        if (string.IsNullOrWhiteSpace(login))
            throw new DomainValidationException($"{nameof(login)} must not be empty");

        if (string.IsNullOrWhiteSpace(firstName))
            throw new DomainValidationException($"{nameof(firstName)} must not be empty");

        if (string.IsNullOrWhiteSpace(lastName))
            throw new DomainValidationException($"{nameof(lastName)} must not be empty");

        if (string.IsNullOrWhiteSpace(email))
            throw new DomainValidationException($"{nameof(email)} must not be empty");

        if (string.IsNullOrWhiteSpace(phone))
            throw new DomainValidationException($"{nameof(phone)} must not be empty");
    }
}
