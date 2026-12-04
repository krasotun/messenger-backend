using Messenger.Core.Domain;
using Messenger.Core.Ports;

namespace Messenger.Core.Application;

public sealed class AccountService(IUserRepository repository)
{
    public User? FindByLogin(string login) => repository.FindByLogin(login);
}
