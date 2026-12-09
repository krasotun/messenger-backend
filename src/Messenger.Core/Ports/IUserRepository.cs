using Messenger.Core.Domain;

namespace Messenger.Core.Ports;

public interface IUserRepository
{
    public void Add(User user);
    public User? FindByLogin(string login);
    public User? FindById(int id);
}
