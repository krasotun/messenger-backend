namespace Messenger.Core.Domain;

public class User(
    Login login,
    FirstName firstName,
    LastName lastName,
    DisplayName? displayName,
    Email email,
    Phone phone,
    PasswordHash passwordHash,
    AvatarPath? avatarPath
)
{
    public int Id { get; private set; }
    public Login Login { get; private set; } = login;
    public FirstName FirstName { get; private set; } = firstName;
    public LastName LastName { get; private set; } = lastName;
    public DisplayName? DisplayName { get; private set; } = displayName;
    public Email Email { get; private set; } = email;
    public Phone Phone { get; private set; } = phone;
    public PasswordHash PasswordHash { get; private set; } = passwordHash;

    public AvatarPath? AvatarPath { get; private set; } = avatarPath;

    internal void AssignId(int id)
    {
        Id = id;
    }

    internal void UpdateProfile(
        Login login,
        FirstName firstName,
        LastName lastName,
        DisplayName? displayName,
        Email email,
        Phone phone
    )
    {
        Login = login;
        FirstName = firstName;
        LastName = lastName;
        DisplayName = displayName;
        Email = email;
        Phone = phone;
    }

    internal void UpdatePasswordHash(PasswordHash passwordHash)
    {
        PasswordHash = passwordHash;
    }
}
