using JetBrains.Annotations;
using Messenger.Core.Domain;
using Messenger.Infrastructure.InMemory;

namespace Messenger.Tests.InMemory;

// 3. Added_users_receive_different_positive_ids — два пользователя с разными логинами, у обоих Id > 0 и Id не равны.
[TestSubject(typeof(InMemoryUserRepository))]
public class InMemoryUserRepositoryTests
{
    private readonly InMemoryUserRepository _repository = new();

    [Fact]
    public void Added_user_can_be_found_by_login()
    {
        var user = TestUserFactory.Create();

        _repository.Add(user);

        var foundUser = _repository.FindByLogin(user.Login.Value);

        Assert.Same(user, foundUser);
    }

    [Fact]
    public void Added_user_can_be_found_by_id()
    {
        var user = TestUserFactory.Create();

        _repository.Add(user);

        var foundUser = _repository.FindById(user.Id);

        Assert.Same(user, foundUser);
    }

    [Fact]
    public void Cannot_add_user_if_login_already_exists()
    {
        var user = TestUserFactory.Create();

        _repository.Add(user);

        var userWithSameLogin = TestUserFactory.Create(id: 2, login: user.Login.Value);

        var loginExistsEx = Assert.Throws<ConflictException>(() =>
            _repository.Add(userWithSameLogin)
        );

        Assert.Equal("Login already exists", loginExistsEx.Message);
    }

    [Fact]
    public void Unknown_login_returns_null()
    {
        var user = TestUserFactory.Create(login: "first");

        _repository.Add(user);

        var foundUser = _repository.FindByLogin("second");

        Assert.Null(foundUser);
    }

    [Fact]
    public void Added_users_receive_different_positive_ids()
    {
        var firstUser = TestUserFactory.Create(login: "first");
        var secondUser = TestUserFactory.Create(login: "second");

        _repository.Add(firstUser);
        _repository.Add(secondUser);

        var firstUserFromRepo = _repository.FindByLogin("first");
        var secondUserFromRepo = _repository.FindByLogin("second");

        Assert.NotNull(firstUserFromRepo);
        Assert.NotNull(secondUserFromRepo);

        Assert.True(firstUserFromRepo.Id > 0);
        Assert.True(secondUserFromRepo.Id > 0);

        Assert.NotEqual(firstUserFromRepo.Id, secondUserFromRepo.Id);
    }
}
