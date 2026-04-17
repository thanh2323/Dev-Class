using DevClass.Domain.Entities;
using DevClass.Domain.Interfaces.Repositories;

namespace DevClass.UnitTests.TestDoubles;

internal sealed class FakeUserRepository : IUserRepository
{
    public List<User> Users { get; } = new();
    public int AddCalls { get; private set; }
    public int UpdateCalls { get; private set; }
    public int DeleteCalls { get; private set; }

    public Task<User?> GetByIdAsync(Guid id, CancellationToken ct = default)
    {
        return Task.FromResult(Users.FirstOrDefault(u => u.Id == id));
    }

    public Task<IEnumerable<User>> GetAllAsync(CancellationToken ct = default)
    {
        return Task.FromResult(Users.AsEnumerable());
    }

    public Task AddAsync(User entity, CancellationToken ct = default)
    {
        Users.Add(entity);
        AddCalls++;
        return Task.CompletedTask;
    }

    public Task UpdateAsync(User entity, CancellationToken ct = default)
    {
        UpdateCalls++;
        return Task.CompletedTask;
    }

    public Task DeleteAsync(Guid id, CancellationToken ct = default)
    {
        DeleteCalls++;
        var user = Users.FirstOrDefault(u => u.Id == id);
        if (user != null)
        {
            Users.Remove(user);
        }
        return Task.CompletedTask;
    }

    public Task<User?> GetByEmailAsync(string email, CancellationToken ct = default)
    {
        return Task.FromResult(
            Users.FirstOrDefault(u => 
                string.Equals(u.Email, email, StringComparison.OrdinalIgnoreCase)));
    }

    public Task<User?> GetByIdWithRoomsAsync(Guid id, CancellationToken ct = default)
    {
        return GetByIdAsync(id, ct);
    }
}