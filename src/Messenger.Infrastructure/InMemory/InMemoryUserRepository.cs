using Messenger.Core.Domain;
using Messenger.Core.Ports;

namespace Messenger.Infrastructure.InMemory;

public sealed class InMemoryUserRepository : IUserRepository
{
    private readonly Dictionary<string, User> _users = [];
    private int _id = 1;

    public void Add(User user)
    {
        user.AssignId(_id);
        _users.Add(user.Login, user);
        _id++;
    }

    public User? FindByLogin(string login) => _users.GetValueOrDefault(login);
}
