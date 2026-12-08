using Messenger.Core.Domain;
using Messenger.Core.Ports;

namespace Messenger.Infrastructure.InMemory;

public sealed class InMemoryUserRepository : IUserRepository
{
    private readonly Dictionary<int, User> _users = [];
    private int _id = 1;

    public void Add(User user)
    {
        if (FindByLogin(user.Login) is not null)
        {
            throw new ConflictException("Login already exists");
        }

        user.AssignId(_id);
        _users.Add(user.Id, user);
        _id++;
    }

    public User? FindByLogin(string login) =>
        _users.Values.FirstOrDefault(user => user.Login == login);

    public User? FindById(int id) => _users.Values.FirstOrDefault(user => user.Id == id);
}
