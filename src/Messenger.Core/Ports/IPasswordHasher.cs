using Messenger.Core.Domain;

namespace Messenger.Core.Ports;

public interface IPasswordHasher
{
    public PasswordHash Hash(string password);

    public bool Verify(string password, PasswordHash passwordHash);
}
